# Gestion de Stock — Analyse & Améliorations Fonctionnelles

> Ce document complète `DOCUMENTATION.md`. Il se concentre uniquement sur les **fonctionnalités**, les **workflows** et la **conception métier** (la partie sécurité a été volontairement exclue, elle a été traitée séparément).

---

## 1. Analyse du Workflow "Nouvelle Vente" / "Nouvel Achat"

### 1.1 Problème identifié : le prix est ressaisi manuellement

Actuellement, dans `Vente/Create` et `Achat/Create` :

1. L'utilisateur choisit un Client (ou Fournisseur) + une date
2. Il ajoute une ligne → `<select>` produit + champ **Quantité** + champ **Prix** (saisi à la main)

**Le souci** : la table `produit` contient déjà une colonne `Prix`. Faire ressaisir le prix à chaque ligne alors qu'il existe déjà sur le produit est une incohérence de conception qui pose plusieurs problèmes concrets :

- **Risque d'erreur de saisie** : un vendeur peut se tromper de prix (faute de frappe, oubli d'une remise, confusion entre deux produits similaires).
- **Pas de garantie de cohérence** : rien n'empêche de vendre à un prix totalement différent du prix catalogue, sans que ce soit une décision volontaire (remise) — c'est juste "parce que le champ est vide et modifiable".
- **Aucune traçabilité de l'écart** : si `PrixVente` diffère de `Produit.Prix`, on ne sait pas si c'est voulu (promotion, négociation) ou une erreur.
- **Incohérence UX** : pourquoi stocker un prix sur le produit s'il faut le retaper à chaque transaction ?

### 1.2 Est-ce que garder un prix par ligne est justifié ?

Oui — **structurellement**, avoir `PrixAchat` sur `LigneAchat` et `PrixVente` sur `LigneVente` est une **bonne pratique** (et à garder), car :
- Le prix d'achat évolue avec les fournisseurs et les négociations (normal qu'il diffère du prix catalogue).
- Le prix de vente peut légitimement varier (promotions, remises client, négociation B2B).
- Sur le plan comptable/historique, il ne faut **jamais** recalculer une vente passée à partir du prix produit actuel (si le prix produit change demain, les ventes passées doivent garder leur prix d'origine figé).

➡️ **Donc la colonne `Prix` par ligne reste indispensable.** Le vrai problème n'est pas la donnée, c'est le **workflow de saisie**.

### 1.3 Correction recommandée du workflow

**Pour une Vente :**
1. L'utilisateur sélectionne un produit dans le `<select>`
2. Le champ **Prix** se **pré-remplit automatiquement** avec `Produit.Prix` (via JS, sans appel serveur — la liste des prix peut être injectée dans une structure JS au chargement de la page, ex. `var prixParProduit = { 1: 25.00, 2: 12.50, ... }`)
3. Le champ Prix reste **modifiable** (pour permettre une remise), mais avec :
   - une indication visuelle si le prix saisi diffère du prix catalogue (ex. badge "Prix modifié" ou couleur différente)
   - éventuellement une contrainte : `PrixVente` ne doit pas être inférieur à 0, et un avertissement (pas un blocage) si `PrixVente < Produit.Prix` (vente à perte potentielle)
4. Le champ **Quantité** doit être **limité dynamiquement** par le stock disponible (voir section 2)

**Pour un Achat :** même logique, mais sans pré-remplissage automatique obligatoire (le prix fournisseur est souvent négocié à chaque commande et peut légitimement ne pas exister encore sur le produit lors du tout premier achat). On peut cependant pré-remplir avec le **dernier prix d'achat connu** pour ce produit/fournisseur, à titre indicatif.

**Bonus** : à la validation de la ligne, proposer une case à cocher "Mettre à jour le prix catalogue du produit avec ce prix" — utile quand le prix change durablement (nouveau tarif fournisseur, ajustement de marge).

---

## 2. Vérification des CRUD — Cas complexes

### 2.1 Vente / Achat (les plus complexes — ViewModel + lignes dynamiques)

| Point vérifié | Statut actuel | Recommandation |
|---|---|---|
| Sélection Client/Fournisseur | ✅ OK | — |
| Ajout dynamique de lignes JS | ✅ OK | Empêcher l'ajout du **même produit deux fois** dans une même commande (fusionner les quantités automatiquement, ou bloquer avec message) |
| Pré-remplissage du prix | ❌ Absent | Voir section 1.3 |
| Contrôle stock disponible à la vente | ❌ Absent | Voir section 2.2 |
| Suppression d'une ligne avant soumission (JS) | Non précisé | Vérifier que la ré-indexation JS des `Lignes[i]` reste correcte après suppression d'une ligne au milieu du tableau (bug classique : les index sautent, le binding ASP.NET côté serveur échoue silencieusement) |
| Modification (Edit) — stratégie delete-all-insert-all | ✅ Fonctionne mais fragile | Voir section 2.3 |
| Minimum une ligne obligatoire | Non précisé | Bloquer côté client **et** serveur la soumission d'une Vente/Achat sans aucune ligne |
| Recalcul du total | Non mentionné dans la doc | Ajouter un total dynamique (JS) affiché en direct + total en lecture seule enregistré ou recalculé en `Details` |

### 2.2 Contrôle de stock à la vente — manquant

Rien dans le workflow n'empêche de vendre plus que le stock disponible. À ajouter :
- **Côté client (JS)** : empêcher de saisir une quantité > stock actuel du produit sélectionné (confort utilisateur, pas suffisant seul)
- **Côté serveur (obligatoire)** : avant `SaveChanges()`, vérifier pour chaque ligne que `Quantite <= Produit.QuantiteStock`, sinon retourner une erreur de validation claire ("Stock insuffisant pour le produit X : disponible 5, demandé 10")
- Cas particulier de l'**Edit** d'une vente existante : le contrôle doit se faire sur le delta (stock actuel + quantité déjà vendue dans cette ligne avant modification), pas sur le stock brut, sinon on bloque à tort la modification d'une vente qui ne change pas la quantité.

### 2.3 Mise à jour du stock — logique centrale manquante dans la doc

C'est le point le plus important de l'application et il n'est pas documenté :
- **Une Vente créée** doit **décrémenter** `Produit.QuantiteStock` pour chaque ligne.
- **Un Achat créé** doit **incrémenter** `Produit.QuantiteStock` pour chaque ligne.
- **La suppression** d'une Vente/Achat doit faire l'opération inverse (ré-incrémenter / ré-décrémenter le stock).
- **La modification** (stratégie delete-all-insert-all) est le cas le plus délicat : il faut d'abord **annuler l'effet des anciennes lignes** sur le stock, puis **appliquer l'effet des nouvelles lignes**, le tout dans une seule transaction (`Database.BeginTransaction()` / `dbContextTransaction.Commit()`), sinon un crash en plein milieu laisse le stock incohérent avec les lignes réellement enregistrées.

**Recommandation concrète** : centraliser cette logique dans une méthode unique (ex. `AjusterStock(int idProduit, int delta)`) appelée systématiquement depuis les contrôleurs Vente et Achat (Create, Edit, Delete), plutôt que de la dupliquer/oublier dans chaque action.

### 2.4 Autres CRUD (Categorie, Client, Fournisseur, Produit, Utilisateur)

| Contrôleur | Vérification | Statut |
|---|---|---|
| **Categorie** | Suppression d'une catégorie utilisée par des produits (cascade désactivée) | ⚠️ À vérifier : que se passe-t-il en base si on supprime une catégorie liée à des produits existants ? Sans cascade, MySQL va probablement lever une erreur de contrainte FK non gérée proprement → prévoir un message utilisateur clair ("Impossible de supprimer : X produits utilisent cette catégorie") plutôt que laisser remonter l'exception SQL brute |
| **Client / Fournisseur** | Suppression si des Ventes/Achats existent | Même remarque : message métier clair au lieu d'une exception SQL |
| **Produit** | Suppression si des lignes d'achat/vente existent | Idem — un produit ayant un historique de mouvement ne devrait probablement jamais être supprimable, seulement désactivable (voir section 3) |
| **Utilisateur** | Suppression de son propre compte pendant qu'on est connecté | Cas non géré à priori — à bloquer ou déconnecter proprement après |
| **Produit → Categorie (`SelectList`)** | Si aucune catégorie n'existe encore, le formulaire Create Produit affichera un `<select>` vide | Ajouter un message d'invite ("Créez d'abord une catégorie") ou un lien direct de création rapide |

---

## 3. Fonctionnalités manquantes à ajouter (métier)

1. **Désactivation plutôt que suppression** pour Produit / Client / Fournisseur (ex. colonne `Actif` bool) : un produit qui a un historique de vente ne peut pas juste disparaître de la base sans casser l'intégrité des lignes passées.
2. **Alerte de rupture / seuil de stock bas** : ajouter un `SeuilAlerte` sur `Produit`, et afficher visuellement (badge rouge) sur le Dashboard et l'Index Produit les articles sous le seuil.
3. **Recalcul et affichage du total** sur les vues Details/Create de Vente et Achat (somme des `Quantite * Prix` des lignes).
4. **Historique des mouvements de stock** : une table `MouvementStock` (IdProduit, Quantite, Type [Entrée/Sortie], Date, Référence [IdVente/IdAchat]) permettrait de justifier à tout moment pourquoi le stock est à telle valeur — actuellement, en cas de doute, il n'y a aucun moyen de remonter à la source d'un écart.
5. **Recherche/filtrage** sur les vues Index (par nom de produit, par client, par plage de dates pour Ventes/Achats) — indispensable dès que les tables dépassent quelques dizaines de lignes.
6. **Pagination** (déjà notée comme piste future) — à prioriser en même temps que la recherche.
7. **Empêcher les doublons de produit dans une même commande** (voir 2.1) — fusion automatique des quantités ou blocage.
8. **Export PDF du bon de vente / bon d'achat** — utile pour un usage réel en boutique/entrepôt (remise au client/fournisseur).
9. **Dashboard enrichi** : top produits vendus, évolution du stock dans le temps, valeur totale du stock (`Σ Prix * QuantiteStock`), pas seulement des compteurs bruts.
10. **Gestion des rôles applicatifs** (Vendeur / Magasinier / Admin) au niveau des fonctionnalités visibles (ex. un vendeur ne devrait pas pouvoir modifier les prix catalogue ou supprimer des catégories) — actuellement tout utilisateur connecté a les mêmes droits sur toutes les actions.

---

## 4. Résumé des priorités

| Priorité | Amélioration |
|---|---|
| 🔴 Haute | Mise à jour automatique du stock (Vente/Achat Create/Edit/Delete) dans une transaction unique |
| 🔴 Haute | Contrôle stock suffisant avant validation d'une vente |
| 🔴 Haute | Pré-remplissage automatique du prix depuis le produit (avec possibilité de modification) |
| 🟠 Moyenne | Gestion propre des erreurs de suppression (FK utilisées) avec message métier |
| 🟠 Moyenne | Empêcher les doublons de produit dans une commande |
| 🟠 Moyenne | Total calculé sur Vente/Achat (Create + Details) |
| 🟡 Basse | Historique des mouvements de stock, alerte seuil, recherche, pagination, export PDF, rôles |
