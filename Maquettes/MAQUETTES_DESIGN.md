# 🎨 Maquettes de l'Application Restaurant IHEC

## Vue d'ensemble

Cette section contient les maquettes interactive s de toutes les interfaces de l'application.

---

## 1️⃣ Écran de Connexion (Login)

### Description

Interface de connexion sécurisée pour tous les utilisateurs. Formulaire d'authentification avec validation email et mot de passe.

### Microflow

```
Utilisateur → Entre Email + Mot de passe
           → Clique "Se connecter"
           → Validation client
           → Envoi au serveur
           → AuthenticationService.Login()
           → ✓ Succès → Dashboard correspondant
           → ✗ Erreur → Message d'erreur + Retry
```

### Éléments de l'Interface

```
┌─────────────────────────────────────┐
│  🍽️ RESTAURANT IHEC                 │
│  Système de Gestion                │
├─────────────────────────────────────┤
│                                     │
│  Email :                            │
│  [___________________________]       │
│                                     │
│  Mot de passe :                     │
│  [___________________________]       │
│                                     │
│  ☐ Se souvenir de moi              │
│                                     │
│  [  Se connecter  ] [  Quitter  ]   │
│                                     │
│  ❌ Identifiants incorrects (si err)│
│                                     │
└─────────────────────────────────────┘
```

### Validations

- ✅ Email non vide
- ✅ Email au format correct (._@._)
- ✅ Mot de passe non vide
- ✅ Mot de passe minimum 8 caractères
- ✅ Vérification en base de données
- ✅ Logging des tentatives

---

## 2️⃣ Dashboard Administrateur

### Description

Tableau de bord principal pour l'administrateur avec accès rapide à toutes les fonctionnalités.

### Layout

```
┌─────────────────────────────────────────────────┐
│ 🍽️ Restaurant IHEC - Admin Dashboard            │ Se déconnecter │
├─────────────────────────────────────────────────┤
│ [Utilisateurs] [Personnel] [Menus] [Rapports]  │ (Navigation)
├─────────────────────────────────────────────────┤
│ BIENVENUE, Admin !                              │
│ Connecté le : 17/04/2026                        │
│                                                 │
│  ┌──────────────┐  ┌──────────────┐             │
│  │ 📊 RAPPORTS  │  │ 👥 USERS     │             │
│  │              │  │              │             │
│  │ Total : 150  │  │ Total : 8    │             │
│  │ Taux 85%     │  │ Admin : 1    │             │
│  └──────────────┘  └──────────────┘             │
│                                                 │
│  ┌──────────────┐  ┌──────────────┐             │
│  │ 🍽️ MENUS     │  │ 📅 SEMAINE   │             │
│  │              │  │              │             │
│  │ Actifs : 7   │  │ Lun-Dim      │             │
│  │ Modifiés     │  │ Voir détail  │             │
│  └──────────────┘  └──────────────┘             │
│                                                 │
│  Opérations rapides :                          │
│  ┌─────────────────┐ ┌─────────────────┐       │
│  │ + Créer User    │ │ + Créer Menu    │       │
│  └─────────────────┘ └─────────────────┘       │
│                                                 │
└─────────────────────────────────────────────────┘
```

---

## 3️⃣ Formulaire Gestion Utilisateurs

### Description

Interface CRUD pour la gestion des utilisateurs (création, modification, suppression, recherche).

### Layout

```
┌──────────────────────────────────────────────────┐
│ Gestion des Utilisateurs                         │
├──────────────────────────────────────────────────┤
│ Nouvelle recherche :                             │
│ [_____________] [  🔍 Chercher  ] [  Réinitial]│
│                                                  │
│ Affichage par rôle : [Admin ▼]                  │
├──────────────────────────────────────────────────┤
│ ID │ Nom        │ Email         │ Rôle  │ Action│
├────┼────────────┼───────────────┼───────┼───────┤
│ 1  │ ADMIN Sys  │admin@**       │ Admin │ ✎ 🗑 │
│ 2  │ BENAISSA M │m.benaissa@   │ Perso │ ✎ 🗑 │
│ 3  │ HAOUARI R  │raouf.haouari@ │ Etud │ ✎ 🗑 │
│    │            │               │       │       │
├──────────────────────────────────────────────────┤
│ [  ➕ Ajouter  ] [  ✏️ Modifier  ] [  ❌ Supp.  ]│
│                                                  │
└──────────────────────────────────────────────────┘
```

### Actions

- ➕ Ajouter : Ouvre formulaire de création
- ✏️ Modifier : Ouvre formulaire d'édition
- ❌ Supprimer : Avec confirmation
- 🔍 Recherche : Filtre par email/nom
- Affichage par rôle

---

## 4️⃣ Dashboard Étudiant - Consultation Menus

### Description

Interface pour les étudiants permettant de consulter les menus disponibles et faire des réservations.

### Layout

```
┌──────────────────────────────────────────────────┐
│ 🍽️ Mes Réservations & Menus Disponibles          │
│                              Se déconnecter     │
├──────────────────────────────────────────────────┤
│ Bonjour, Raouf HAOUARI !                        │
│                                                  │
│ ┌─ MENUS DE LA SEMAINE ────────────────────────┐│
│ │                                               ││
│ │ Lundi 17/04  │ Couscous Royal aux Légumes    ││
│ │ 8,50 DT      │ Dessert : Tarte aux Fraises  ││
│ │ ✓ 96/100     │ Boisson : Jus d'Orange       ││
│ │ [  Réserver  ]                               ││
│ │                                               ││
│ │ Mardi 18/04  │ Pâtes à la Carbonara         ││
│ │ 7,50 DT      │ Dessert : Mousse au Choco    ││
│ │ ✓ 100/100    │ Boisson : Eau Minérale       ││
│ │ [✓ Réservé]   (Déjà réservé)                ││
│ │                                               ││
│ │ ...                                           ││
│ │                                               ││
│ └───────────────────────────────────────────────┘│
│                                                  │
└──────────────────────────────────────────────────┘
```

### Fonctionnalités

- ✅ Affichage calendrier hebdomadaire
- ✅ Détails du menu (plat, dessert, boisson)
- ✅ Prix et places disponibles
- ✅ Statut de réservation
- ✅ Bouton Réserver (désactivé si déjà réservé)

---

## 5️⃣ Interface Réservation Détail

### Description

Formulaire de réservation avec détails complètes du menu et confirmation.

### Layout

```
┌──────────────────────────────────────────────────┐
│ Effectuer une Réservation - LUNDI 17/04/2026    │
├──────────────────────────────────────────────────┤
│                                                  │
│ Détails du Menu :                               │
│ ┌────────────────────────────────────────────┐  │
│ │ Date : Lundi 17 Avril 2026                 │  │
│ │ Prix : 8,50 DT                             │  │
│ │ Plat Principal : Couscous Royal            │  │
│ │ Dessert : Tarte aux Fraises                │  │
│ │ Boisson : Jus d'Orange                     │  │
│ │ Places disponibles : 96 / 100              │  │
│ │ Description : Couscous préparé avec soin  │  │
│ └────────────────────────────────────────────┘  │
│                                                  │
│ Vos informations :                              │
│ Nom : Raouf HAOUARI                             │
│ Email : raouf.haouari@ihec.edu.tn              │
│                                                  │
│ Commentaires spéciaux (optionnel) :             │
│ [_____________________________________]        │
│ (Ex: Allergies, préférences, etc.)             │
│                                                  │
│ ☐ J'accepte les conditions d'utilisation      │
│                                                  │
│ [  ✅ Confirmer Réservation  ] [  Annuler  ]   │
│                                                  │
│ ✓ Réservation confirmée ! (si succès)          │
│                                                  │
└──────────────────────────────────────────────────┘
```

---

## 6️⃣ Historique Réservations Étudiant

### Description

Liste complète des réservations passées, présentes et futures d'un étudiant.

### Layout

```
┌──────────────────────────────────────────────────┐
│ Historique de Mes Réservations                  │
├──────────────────────────────────────────────────┤
│                                                  │
│ Filtrer : [Toutes ▼] [Trier par date ▼]       │
│                                                  │
│ ┌─────────────────────────────────────────────┐ │
│ │ Date │ Plat        │ Statut   │ Action     │ │
│ ├──────┼─────────────┼──────────┼────────────┤ │
│ │ 17/04│ Couscous    │ ✓ Confirmée │ Annuler│──│→ Affiche si < 24h
│ │ 18/04│ Pâtes       │ ✓ Confirmée │ Annuler│──│→ Affiche si < 24h
│ │ 19/04│ Poulet      │ ✓ Confirmée │        │  │→ Trop tard pour annuler
│ │ 20/04│ Brochettes  │ ❌ Annulée   │ -      │  │
│ │ 21/04│ Tajine      │ ⏳ En_attente │ -      │  │
│ │ ...  │             │            │        │  │
│ │      │             │            │        │  │
│ └─────────────────────────────────────────────┘ │
│                                                  │
│ Statistiques :                                  │
│ Total réservations : 12                        │
│ Confirmées : 10 | Annulées : 2 | En attente : 0│
│                                                  │
└──────────────────────────────────────────────────┘
```

---

## 7️⃣ Gestion Personnel (CRUD)

### Description

Interface de gestion du personnel du restaurant (ajout, modification, suppression).

### Layout

```
┌──────────────────────────────────────────────────┐
│ Gestion du Personnel                             │
├──────────────────────────────────────────────────┤
│ Recherche : [_____________] [  🔍 Chercher  ]   │
│                                                  │
│ ID │ Nom        │ Poste           │ Depuis │ Act│
├────┼────────────┼─────────────────┼────────┼────┤
│ 1  │ BEN AÏSSA  │ Chef Cuisinier  │ 2022   │ ✎ 🗑│
│ 2  │ FATHALLAH  │ Serveur         │ 2023   │ ✎ 🗑│
│ 3  │ TRIGUI F   │ Asst Cuisine    │ 2023   │ ✎ 🗑│
│    │            │                 │        │   │
├──────────────────────────────────────────────────┤
│ [  ➕ Ajouter  ] [  ✏️ Modifier  ] [  ❌ Supp.  ]│
│                                                  │
├──────────────────────────────────────────────────┤
│ Formulaire Édition (si sélectionné) :           │
│                                                  │
│ Nom : [_____________________]                   │
│ Prénom : [_____________________]                │
│ Poste : [_____________________]                 │
│ Téléphone : [_____________________]             │
│ Email : [_____________________]                 │
│ Date Embauche : [____/____ / ____]              │
│                                                  │
│ [ ✅ Enregistrer ] [ 🔄 Réinit ] [ ❌ Fermer ]  │
│                                                  │
└──────────────────────────────────────────────────┘
```

---

## 🎨 Guide Visuel & Palette de Couleurs

### Couleurs Principales

```
Couleur Primaire (Actions) : #2196F3 (Bleu)
Couleur Secondaire (Info) : #4CAF50 (Vert)
Couleur Danger (Suppression) : #F44336 (Rouge)
Couleur Avertissement : #FF9800 (Orange)
Couleur Succès : #8BC34A (Vert clair)
Fond : #F5F5F5 (Gris clair)
Texte : #333333 (Gris foncé)
Bordures : #CCCCCC (Gris léger)
```

### Éléments UI Récurrents

- **Bouton Principal** : Bleu, texte blanc, 40px hauteur
- **Bouton Secondaire** : Gris, texte noir, 40px hauteur
- **Bouton Danger** : Rouge, texte blanc, 40px hauteur
- **Champ Texte** : Bordure grise, padding 8px
- **Alertes** : Icons + Texte, couleur selon type
- **DataGrid** : Rayures alternées, hover highlight
- **Navigation** : Menu horizontal au-dessus du contenu

---

## 📐 Spécifications

### Résolution

- Desktop : 1024x768 minimum
- Responsive : S'adapte à la fenêtre

### Fonts

- Titres : Arial Bold, 18px
- Sous-titres : Arial, 14px
- Contenu : Arial, 12px
- Monospace : Courier New, 11px

### Spacing

- Padding content : 16px
- Margin entre sections : 12px
- Padding buttons : 8px 16px

### Animations

- Hover button : 0.2s transition
- Transition modals : 0.3s
- Messages : Auto-dismiss après 5s

---

## ✅ Checklist Implémentation

- [ ] Login Form responsive
- [ ] Dashboard Admin avec statistiques live
- [ ] Formulaires CRUD ergonomiques
- [ ] Interface Étudiant intuitive
- [ ] Historique avec filters
- [ ] Personnel gestion
- [ ] Validations en temps réel
- [ ] Messages de feedback visuels
- [ ] Navigation cohérente
- [ ] Responsive sur plusieurs résolutions

---

**Maquettes Version 1.0 - 17/04/2026**
