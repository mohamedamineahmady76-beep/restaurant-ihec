# PHASE 1 : ANALYSE ET CONCEPTION

## Gestion du Restaurant IHEC

---

## 📊 1. ANALYSE DES BESOINS

### 1.1 Contexte du Projet

L'IHEC souhaite mettre en place une application de gestion pour son restaurant afin de :

- Simplifier la gestion des réservations de repas
- Optimiser la gestion des menus hebdomadaires
- Gérer efficacement le personnel
- Centraliser les utilisateurs en fonction de leurs rôles

### 1.2 Acteurs Identifiés

#### 👤 **Administrateur**

- **Rôle** : Gestion complète de l'application
- **Responsabilités** :
  - Créer/modifier/supprimer les utilisateurs
  - Gérer les rôles et les droits d'accès
  - Créer et modifier les menus de la semaine
  - Gérer le personnel du restaurant
  - Consulter les statistiques et rapports

#### 👤 **Personnel du Restaurant**

- **Rôle** : Opérationnel
- **Responsabilités** :
  - Voir la liste des réservations du jour
  - Consulter les menus
  - Profil en lecture seule

#### 👨‍🎓 **Étudiant**

- **Rôle** : Client final
- **Responsabilités** :
  - Consulter les menus disponibles
  - Réserver un repas (max 1 par jour)
  - Annuler une réservation
  - Consulter l'historique des réservations

---

## 🗂️ 2. MODÈLE CONCEPTUEL DE DONNÉES (MCD)

### 2.1 Entités Principales

#### **Entité UTILISATEUR**

| Attribut     | Type        | Description                            |
| ------------ | ----------- | -------------------------------------- |
| Id           | Identifiant | Clé primaire                           |
| Nom          | Texte       | Nom de l'utilisateur                   |
| Prenom       | Texte       | Prénom de l'utilisateur                |
| Email        | Texte       | Email unique, identifiant de connexion |
| MotDePasse   | Texte       | Mot de passe hachérisé                 |
| Role         | Énumération | { Admin, Personnel, Etudiant }         |
| DateCreation | Date/Heure  | Timestamp de création                  |
| EstActif     | Booléen     | Soft delete (par défaut 1)             |

#### **Entité PERSONNEL**

| Attribut     | Type        | Description                   |
| ------------ | ----------- | ----------------------------- |
| Id           | Identifiant | Clé primaire                  |
| Nom          | Texte       | Nom complet                   |
| Prenom       | Texte       | Prénom                        |
| Poste        | Texte       | Chef cuisinier, Serveur, etc. |
| Telephone    | Texte       | Numéro de téléphone           |
| Email        | Texte       | Email professionnel           |
| DateEmbauche | Date        | Début du contrat              |
| EstActif     | Booléen     | Soft delete                   |

#### **Entité MENU**

| Attribut                | Type        | Description                          |
| ----------------------- | ----------- | ------------------------------------ |
| Id                      | Identifiant | Clé primaire                         |
| DateMenu                | Date        | Date du menu (UNIQUE)                |
| PlatPrincipal           | Texte       | Plat principal du jour               |
| Dessert                 | Texte       | Dessert proposé                      |
| Boisson                 | Texte       | Boisson proposée                     |
| Prix                    | Monétaire   | Prix du repas                        |
| NombrePlacesDisponibles | Entier      | Nombre de places (initiallement 100) |
| EstActif                | Booléen     | Le menu est-il disponible ?          |

#### **Entité RESERVATION**

| Attribut        | Type          | Description                        |
| --------------- | ------------- | ---------------------------------- |
| Id              | Identifiant   | Clé primaire                       |
| UtilisateurId   | Clé étrangère | Référence à UTILISATEUR (étudiant) |
| MenuId          | Clé étrangère | Référence à MENU                   |
| DateReservation | Date/Heure    | Moment de la réservation           |
| Statut          | Énumération   | { Confirmee, Annulee, En_attente } |

---

### 2.2 Relations et Cardinalités

```
┌─────────────┐
│ UTILISATEUR │
│ (Admin)     │
└──────┬──────┘
       │
       │ 1..* (génère)
       │
       ▼
┌─────────────┐         1..*          ┌─────────┐
│  UTILISATEUR├──────────(réserve)────►│  MENU   │
│ (Étudiant)  │                       └─────────┘
└─────────────┘

┌──────────┐                          ┌─────────┐
│ PERSONNEL│ (travaille)             │ MENU    │
└──────────┘                          └─────────┘

RESERVATION (UtilisateurId, MenuId) → Relation many-to-many virtuelle
```

### 2.3 Cardinalités Détaillées

| Relation                    | Cardinalité | Contraintes                                       |
| --------------------------- | ----------- | ------------------------------------------------- |
| Admin :: Utilisateurs       | 1..\*       | Un admin gère plusieurs utilisateurs              |
| Étudiant :: Réservations    | 1..\*       | Un étudiant peut avoir plusieurs réservations     |
| Menu :: Réservations        | 1..\*       | Un menu peut être réservé par plusieurs étudiants |
| Utilisateur :: Réservations | 1..\*       | Clé étrangère                                     |

---

## 📋 3. MODÈLE LOGIQUE DE DONNÉES (MLD)

### 3.1 Transformation du MCD en Tables

#### **Table UTILISATEUR**

```sql
UTILISATEUR (
    PK: Id,
    Nom,
    Prenom,
    Email [UNIQUE],
    MotDePasse,
    Role,
    DateCreation,
    EstActif
)
```

#### **Table PERSONNEL**

```sql
PERSONNEL (
    PK: Id,
    Nom,
    Prenom,
    Poste,
    Telephone,
    Email,
    DateEmbauche,
    EstActif
)
```

#### **Table MENU**

```sql
MENU (
    PK: Id,
    DateMenu [UNIQUE],
    PlatPrincipal,
    Dessert,
    Boisson,
    Prix,
    NombrePlacesDisponibles,
    EstActif
)
```

#### **Table RESERVATION**

```sql
RESERVATION (
    PK: Id,
    FK: UtilisateurId → UTILISATEUR.Id,
    FK: MenuId → MENU.Id,
    DateReservation,
    Statut,
    UC: (UtilisateurId, MenuId) [Une réservation par jour max]
)
```

### 3.2 Clés et Index

| Table       | Index                   | Type     | Justification                   |
| ----------- | ----------------------- | -------- | ------------------------------- |
| UTILISATEUR | Email                   | UNIQUE   | Authentification rapide         |
| UTILISATEUR | Role                    | Standard | Filtrage par rôle               |
| MENU        | DateMenu                | UNIQUE   | Garantir un seul menu/jour      |
| MENU        | DateMenu                | Standard | Recherche chronologique         |
| RESERVATION | UtilisateurId           | Standard | Récupérer réservations/étudiant |
| RESERVATION | MenuId                  | Standard | Récupérer réservations/menu     |
| RESERVATION | (UtilisateurId, MenuId) | UNIQUE   | Contrainte métier               |

### 3.3 Normalisation

✅ **1ère Forme Normale (1NF)** : Aucun attribut multivalué
✅ **2e Forme Normale (2NF)** : Pas de dépendance partielle
✅ **3e Forme Normale (3NF)** : Pas de dépendance transitive

---

## 🎬 4. DIAGRAMMES DE CAS D'UTILISATION

### 4.1 Cas d'Utilisation - ADMINISTRATEUR

```
┌─────────────────────────────────────────┐
│        ADMINISTRATEUR                   │
└─────────────────────────────────────────┘
              │
       ┌──────┼──────┐
       ▼      ▼      ▼
   ┌────────────┐  ┌─────────────┐  ┌──────────────┐
   │ Gérer      │  │ Gérer       │  │ Gérer        │
   │ Utilisateurs│  │ Personnel   │  │ Menus        │
   └────┬───────┘  └─────┬───────┘  └──────┬───────┘
        │                │                 │
    ┌───┴────────────┬───┴────────┬────────┴──────┐
    ▼                ▼            ▼               ▼
┌────────┐      ┌─────────┐  ┌───────┐    ┌──────────┐
│ Ajouter│      │ Modifier│  │Chercher│   │ Afficher │
│ Activer│      │ Supprimer│ │ Filtrer│   │ Calendrier│
│ Bloquer│      └─────────┘  └───────┘    └──────────┘
└────────┘

Fonctionnalités Additionnelles :
- Consulter Statistiques
- Exporter Rapports
- Gérer Droits d'Accès
```

### 4.2 Cas d'Utilisation - PERSONNEL

```
┌─────────────────────────────────────────┐
│        PERSONNEL                        │
└─────────────────────────────────────────┘
              │
       ┌──────┴──────┐
       ▼             ▼
   ┌────────────┐  ┌─────────────┐
   │ Consulter  │  │ Consulter   │
   │ Réservations│  │ Menu du Jour│
   └────────────┘  └─────────────┘
```

### 4.3 Cas d'Utilisation - ÉTUDIANT

```
┌─────────────────────────────────────────┐
│        ÉTUDIANT                         │
└─────────────────────────────────────────┘
              │
       ┌──────┼──────────┐
       ▼      ▼          ▼
   ┌────────────┐  ┌─────────────┐  ┌──────────────┐
   │ Réserver   │  │ Annuler     │  │ Consulter    │
   │ un Repas   │  │ Réservation │  │ Historique   │
   └────┬───────┘  └─────┬───────┘  └──────┬───────┘
        │                │                 │
        └──┬─────────────┴─────────────────┤
           │ Conditions                    │
           ├─ Menu disponible              │
           ├─ Une réserve max/jour         │
           ├─ Places disponibles           │
           └─ Authentification requise     │
```

---

## 5. CONTRAINTES MÉTIER

### 5.1 Règles de Gestion

| ID  | Contrainte                | Description                                |
| --- | ------------------------- | ------------------------------------------ |
| C1  | Un email = Un utilisateur | Email UNIQUE dans UTILISATEUR              |
| C2  | Un menu par jour          | DateMenu UNIQUE dans MENU                  |
| C3  | Une réserve/jour/etudiant | Contrainte UNIQUE (Utilisateur, Menu)      |
| C4  | Places limitées           | NombrePlacesDisponibles >= 0               |
| C5  | Roles valides             | Role IN ('Admin', 'Personnel', 'Etudiant') |
| C6  | Soft Delete               | Aucune suppression physique                |
| C7  | Mots de passe sécurisés   | Hachage BCrypt obligatoire                 |

### 5.2 Opérations Critiques

| Opération           | Transactions        | Vérifications            |
| ------------------- | ------------------- | ------------------------ |
| Réserver un repas   | OUI - Atomicité     | Places dispo + Une/jour  |
| Annuler réservation | OUI - Libérer place | Incrémenter NombrePlaces |
| Créer utilisateur   | OUI                 | Email unique             |
| Supprimer (soft)    | OUI                 | Cascade soft-delete      |

---

## ✅ 6. PROCHAINES ÉTAPES

### Phase 2 : Base de Données

- [ ] Créer les scripts SQL complets
- [ ] Implémenter les procédures stockées
- [ ] Créer les triggers
- [ ] Insérer les données de test

### Phase 3 : Application C#

- [ ] Architecture en couches
- [ ] Classes modèles
- [ ] Couche DAL
- [ ] Couche métier

---

## 📝 Signatures

| Rôle              | Date       | Signature  |
| ----------------- | ---------- | ---------- |
| Analyseur Système | 17/04/2026 | ✓ Agent IA |
| Chef de Projet    | -          | -          |
| Client            | -          | -          |

---

**Document généré automatiquement le : 17/04/2026**  
**Version : 1.0**
