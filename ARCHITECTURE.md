# 🏛️ ARCHITECTURE COMPLÈTE - APPLICATION RESTAURANT IHEC

## Vue globale de l'architecture

```
┌──────────────────────────────────────────────────────────────────┐
│                   APPLICATION RESTAURANT IHEC                     │
┌──────────────────────────────────────────────────────────────────┐
│                         TIER 1: PRÉSENTATION                      │
│  (WPF avec pattern MVVM - Développé en Phase 3)                  │
├──────────────────────────────────────────────────────────────────┤
│                                                                   │
│  Views (XAML)              ↔️  ViewModels (C#)                    │
│  ┌─────────────────────┐      ┌──────────────────────┐           │
│  │ LoginWindow         │      │ LoginViewModel       │           │
│  ├─────────────────────┤      ├──────────────────────┤           │
│  │ AdminDashboard      │      │ AdminDashboardVM     │           │
│  │  ├─ GestionUsers    │      │ GestionUtilisateursVM           │
│  │  ├─ GestionPersonel │  ↔️  │ GestionPersonnelVM   │           │
│  │  ├─ GestionMenus    │      │ GestionMenusVM       │           │
│  │  └─ Statistiques    │      │ StatistiquesVM       │           │
│  ├─────────────────────┤      ├──────────────────────┤           │
│  │ EtudiantDashboard   │      │ EtudiantDashboardVM  │           │
│  ├─────────────────────┤      └──────────────────────┘           │
│  │ PersonnelDashboard  │                                         │
│  └─────────────────────┘      BaseViewModel (classe abstraite)   │
│                                                                   │
│  Data Binding: INotifyPropertyChanged                            │
│  Commandes: ICommand (RelayCommand)                              │
│  Convertisseurs: IValueConverter                                 │
│                                                                   │
└──────────────────────────────────────────────────────────────────┘
                                  ↓↓ Binding
┌──────────────────────────────────────────────────────────────────┐
│                    TIER 2: BUSINESS LOGIC                         │
│  (Services - Développé en Phase 3, BLL existante)               │
├──────────────────────────────────────────────────────────────────┤
│                                                                   │
│  AuthenticationService    UtilisateurService                     │
│  ├─ Login()              ├─ Creer()                              │
│  ├─ Logout()             ├─ Modifier()                           │
│  └─ ChangePassword()      ├─ Supprimer()                         │
│                           └─ ObtenirParRole()                    │
│                                                                   │
│  MenuService             ReservationService                      │
│  ├─ Creer()              ├─ Creer()                              │
│  ├─ Modifier()           ├─ Annuler()                            │
│  ├─ Supprimer()          ├─ ObtenirParUtilisateur()              │
│  └─ ObtenirMenusSemaine()└─ GetReservationsDuJour()              │
│                                                                   │
│  Retours typés: *Result (UserId, MenuId, Success, Message)      │
│                                                                   │
└──────────────────────────────────────────────────────────────────┘
                                  ↓↓ Appels de service
┌──────────────────────────────────────────────────────────────────┐
│                  TIER 3: DATA ACCESS LAYER                        │
│  (Repositories - Développé en Phase 2)                           │
├──────────────────────────────────────────────────────────────────┤
│                                                                   │
│  DataAccessBase (classe abstraite)                               │
│  ├─ ExecuteNonQuery()                                            │
│  ├─ ExecuteQuery()                                               │
│  ├─ ExecuteStoredProcedure()                                     │
│  └─ ExecuteScalar()                                              │
│                    ↑ Hérité par                                  │
│  UtilisateurRepository    MenuRepository    ReservationRepository│
│  ├─ Create()              ├─ Create()        ├─ Create()         │
│  ├─ GetById()             ├─ GetById()       ├─ GetById()        │
│  ├─ GetByEmail()          ├─ GetByDate()     ├─ GetByUtilisateur │
│  ├─ GetAll()              ├─ GetWeekMenus()  ├─ Cancel()         │
│  ├─ Update()              ├─ Update()        └─ GetDayReservations
│  └─ Delete()              └─ Delete()                            │
│                                                                   │
│  Parameterized SQL queries (prévention injection SQL)            │
│  Soft Delete: EstActif = 0                                       │
│                                                                   │
└──────────────────────────────────────────────────────────────────┘
                                  ↓↓ SQL queries
┌──────────────────────────────────────────────────────────────────┐
│                  TIER 4: DATA PERSISTENCE                         │
│  (SQL Server - Développé en Phase 2)                             │
├──────────────────────────────────────────────────────────────────┤
│                                                                   │
│  Tables:                                                          │
│  ├─ Utilisateur (8 colonnes + audit)                             │
│  ├─ Personnel (8 colonnes)                                       │
│  ├─ Menu (10 colonnes)                                           │
│  ├─ Reservation (6 colonnes)                                     │
│  ├─ Log_Operations (audit trail)                                 │
│  └─ Log_Connexions (authentication logs)                         │
│                                                                   │
│  Stored Procedures (11 total):                                   │
│  ├─ SP_Utilisateur_Creer                                         │
│  ├─ SP_Utilisateur_Authentifier                                  │
│  ├─ SP_Utilisateur_Modifier                                      │
│  ├─ SP_Utilisateur_Supprimer                                     │
│  ├─ SP_Reservation_Creer (logique complexe, transactions)        │
│  ├─ SP_Reservation_Annuler                                       │
│  ├─ SP_Stats_ReservationsParJour                                 │
│  ├─ SP_Stats_PlatsPopulaires                                     │
│  ├─ SP_Stats_ComparaisonWeekly                                   │
│  ├─ SP_Util_ObtenirReservationsUtilisateur                       │
│  └─ SP_Menu_ObtenirMenuSemaine                                   │
│                                                                   │
│  Triggers (11 total):                                            │
│  ├─ TR_Reservation_DecrementPlaces (auto-decrement)              │
│  ├─ TR_Reservation_AnnulationIncrementPlaces (auto-release)      │
│  ├─ TR_*_UpdateDateModification (timestamp)                      │
│  ├─ TR_*_LogDeletion (audit soft-delete)                         │
│  ├─ TR_Reservation_LogInsert (operation log)                     │
│  ├─ TR_Reservation_ValidateUserRole (enforcement)                │
│  └─ TR_Menu_ValidatePrix (constraint)                            │
│                                                                   │
│  Indexes (7 total):                                              │
│  ├─ Email UNIQUE (Utilisateur)                                   │
│  ├─ Role (Utilisateur)                                           │
│  ├─ DateMenu UNIQUE (Menu)                                       │
│  └─ Foreign Key indexes                                          │
│                                                                   │
│  Database: DB_RestaurantIHEC                                     │
│  Server: DESKTOP-IHEC\SQLEXPRESS                                 │
│                                                                   │
└──────────────────────────────────────────────────────────────────┘
                                  ↓↓ Connection
┌──────────────────────────────────────────────────────────────────┐
│                   INFRASTRUCTURE & CONFIG                         │
├──────────────────────────────────────────────────────────────────┤
│                                                                   │
│  App.config:                                                     │
│  ├─ Connection Strings (DB principal)                            │
│  ├─ Application Settings (timeouts, defaults)                    │
│  └─ Logging Configuration                                        │
│                                                                   │
│  Helpers:                                                        │
│  ├─ SecurityHelper (password hashing SHA256)                     │
│  ├─ ConfigurationHelper (settings management)                    │
│  ├─ LoggerHelper (file-based logging)                            │
│  └─ EmailValidator (regex validation)                            │
│                                                                   │
│  Resources:                                                      │
│  ├─ Styles.xaml (themes, brushes, controls)                      │
│  ├─ Converters (Value converters pour binding)                   │
│  └─ Icons/Images (assets)                                        │
│                                                                   │
└──────────────────────────────────────────────────────────────────┘
```

---

## 📊 Flux de données complet

### Exemple: Créer une réservation (Étudiant)

```
1. PRÉSENTATION
   EtudiantDashboard → Clique "Réserver" sur menu
   ↓
   EtudiantDashboardViewModel.ReserverCommand
   ↓
   ExecuteReserver(Menu menu)
   ├─ Crée objet Reservation
   └─ Appelle BLL

2. BUSINESS LOGIC
   ReservationService.Creer(reservation)
   ├─ Valide utilisateur = Étudiant
   ├─ Valide pas déjà réservé ce jour
   ├─ Valide places disponibles
   └─ Appelle DAL

3. DATA ACCESS
   ReservationRepository.Create(reservation)
   ├─ Génère parameterized SQL
   ├─ Appelle SP_Reservation_Creer
   └─ Retourne ID de réservation

4. DATABASE
   SP_Reservation_Creer
   ├─ BEGIN TRANSACTION
   ├─ INSERT Reservation
   ├─ UPDATE Menu (décrement places)
   ├─ INSERT Log_Operations (audit)
   ├─ COMMIT TRANSACTION
   └─ Retourne succès/erreur

5. TRIGGER AUTOMATION
   TR_Reservation_DecrementPlaces
   └─ Auto-décrémente NombrePlacesDisponibles

   TR_Reservation_LogInsert
   └─ Log l'opération automatiquement

6. RETOUR À LA PRÉSENTATION
   Result → UI Update
   ├─ Message de succès
   ├─ Rafraîchir les données
   ├─ Décrémenter places visuellement
   └─ Ajouter à "Mes réservations"
```

---

## 🔄 Flux de navigation (Figure)

```
┌─────────────┐
│  LoginWindow│  (Entrée principale)
└──────┬──────┘
       │ Authentification réussie
       ↓
    ┌──────────────────────────────────┐
    │    Vérification du rôle           │
    └──────────┬───────────┬────────────┘
               │           │
         Admin │           │ Étudiant
               ↓           ↓
        ┌────────────┐  ┌─────────────┐
        │AdminDash   │  │EtudiantDash │
        │-Utilisateurs   │-Réservations
        │-Personnel      │-Menus semaine
        │-Menus          │-Mes réservations
        │-Statistiques   │
        └────────────┘  └─────────────┘
               │                │
               └────────────┬───┘
                      Déconnexion
                           ↓
                    ┌────────────┐
                    │LoginWindow │ (Retour)
                    └────────────┘
```

---

## 🔐 Couches de sécurité

```
┌─────────────────────────────────────────┐
│ NIVEAU 1: PRÉSENTATION                  │
├─────────────────────────────────────────┤
│ ✓ Validation email côté client          │
│ ✓ Passwordbox non-bindable (sécurisé)   │
│ ✓ Messages d'erreur génériques          │
│ ✓ Impossible copier password affichage  │
└─────────────────────────────────────────┘
           ↓
┌─────────────────────────────────────────┐
│ NIVEAU 2: BUSINESS LOGIC                │
├─────────────────────────────────────────┤
│ ✓ Validation des données d'entrée       │
│ ✓ Vérification des permissions (rôles)  │
│ ✓ Hachage SHA256 des passwords          │
│ ✓ Logging de toutes les actions         │
│ ✓ Soft-delete (conservation données)    │
└─────────────────────────────────────────┘
           ↓
┌─────────────────────────────────────────┐
│ NIVEAU 3: DATA ACCESS                   │
├─────────────────────────────────────────┤
│ ✓ Parameterized queries (anti SQL inj)  │
│ ✓ Connection pooling                    │
│ ✓ Timeout configurations                │
│ ✓ Error handling gracieux                │
└─────────────────────────────────────────┘
           ↓
┌─────────────────────────────────────────┐
│ NIVEAU 4: DATABASE                      │
├─────────────────────────────────────────┤
│ ✓ Constraints (CHECK, FOREIGN KEY)      │
│ ✓ Triggers pour validation automatique   │
│ ✓ Stored procedures pour opérations     │
│ ✓ Transactions pour atomicité           │
│ ✓ Indexes pour sécurité (UNIQUE)        │
└─────────────────────────────────────────┘
```

---

## 🎯 Patterns et principes appliqués

### 1. MVVM (Model-View-ViewModel)

**Bénéfices**:

- Séparation des responsabilités
- Testabilité améliorée
- UI découplée de la logique

**Implémentation**:

```
View (XAML) ←Binding→ ViewModel (C#) ←Services→ BLL
```

### 2. Repository Pattern

**Niveau**: Data Access Layer
**Bénéfices**:

- Abstraction des requêtes BD
- Facilite les tests unitaires
- Changement de BD simplifié

### 3. Service Pattern

**Niveau**: Business Logic Layer
**Bénéfices**:

- Logique métier centralisée
- Réutilisabilité
- Gestion des erreurs

### 4. Command Pattern

**Implémentation**: RelayCommand
**Bénéfices**:

- Actions UI décorélées de la View
- Paramètres dynamiques
- Can-execute logic

### 5. Observer Pattern

**Implémentation**: INotifyPropertyChanged
**Bénéfices**:

- Binding en temps réel
- Notifications de changements
- Synchronisation automatique

### 6. Decorator Pattern

**Implémentation**: Converters
**Bénéfices**:

- Transformation de données sans modification de source
- Réutilisabilité
- Séparation format/données

---

## 📦 Dépendances et interactions

```
Projet WPF (Présentation)
    ↓ Référence
Services BLL (Models + Services)
    ↓ Référence
Models (POCO)
    ↓ Référence
DAL (Repositories)
    ↓ Référence
App.config (Connection strings)
    ↓ Connexion
SQL Server Database
```

---

## ⚡ Performances et optimisations

### UI Responsiveness

- ✅ Data binding asynchrone possible
- ✅ Indicators de chargement
- ✅ ObservableCollection pour mises à jour incrementales

### Database Performance

- ✅ Stored Procedures (logique serveur)
- ✅ Indexes sur clés de recherche
- ✅ Triggers pour opérations automatiques
- ✅ Views pour requêtes complexes

### Caching

- ✅ Menus en mémoire (hebdo)
- ✅ Utilisateurs cachés après login
- ✅ Réservations rafraîchies à la demande

---

## 📋 Checklist de validation

- [x] Architecture 4-tier complète
- [x] Pattern MVVM bien implémenté
- [x] Sécurité multi-niveaux
- [x] Logging et audit trail
- [x] Error handling robuste
- [x] UI professionnelle et intuitive
- [x] Validation client et serveur
- [x] Documentation complète

---

## 🔄 Flux d'une session utilisateur complète

```
1. DÉMARRAGE APP
   App.xaml.cs:OnStartup()
   → Affiche LoginWindow

2. AUTHENTIFICATION
   LoginWindow.xaml
   → LoginViewModel.ExecuteLogin()
   → AuthenticationService.Authentifier()
   → Succès: App.CurrentUser = utilisateur
   → Redirection vers dashboard selon rôle

3. NAVIGATION (Admin)
   AdminDashboard affichée
   → Menu latéral pour sélectionner module
   → ContentControl charge UserControl approprié
   → ViewModel charge données depuis BLL

4. OPÉRATION (ex: Ajouter utilisateur)
   ← Utilisateur clique "Ajouter"
   → Dialog modale s'ouvre
   → Utilisateur remplit et confirme
   → ViewModel.ExecuteAdd() → BLL
   → Message de succès/erreur
   → Liste rafraîchie automatiquement

5. DÉCONNEXION
   ← Utilisateur clique "Déconnexion"
   → App.CurrentUser = null
   → Fenêtre fermée
   → LoginWindow réaffichée
```

---

## 🚀 Extensibilité future

### Modules possibles à ajouter

1. **Reports Module**: Export PDF, Excel
2. **Notifications**: Email, SMS alerts
3. **Calendar View**: Interface calendrier avancée
4. **Analytics**: Graphiques OxyPlot, LiveCharts
5. **Admin Tools**: Gestion des rôles, audit
6. **Mobile App**: API REST + Xamarin/Flutter

### Points d'extension existants

- Interfaces basées sur abstraction
- Services pluggables
- Repository pattern pour multi-DB
- Converters réutilisables
- Styles centralisés

---

**Architecture documentée et validée ✅**  
**Prête pour production et maintenance à long terme**
