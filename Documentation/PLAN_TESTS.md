# 🧪 Plan de Tests - Restaurant IHEC

## 📋 Couverture de Test

Ce document décrit les scénarios de test pour valider toutes les fonctionnalités de l'application.

---

## 1. TESTS D'AUTHENTIFICATION

### TC_AUTH_001 : Connexion avec identifiants valides

**Objectif** : Vérifier qu'un utilisateur valide peut se connecter  
**Données de test** :

- Email : `admin@ihec.edu.tn`
- Mot de passe : `Admin@123!`

**Étapes** :

1. Lancer l'application
2. Remplir le formulaire login
3. Cliquer "Se connecter"

**Résultat attendu** : ✅ Authentification réussie → Dashboard Admin

**Résultat réel** : À remplir après test

---

### TC_AUTH_002 : Connexion avec mot de passe invalide

**Objectif** : Rejeter les mauvais mots de passe  
**Données** :

- Email : `admin@ihec.edu.tn`
- Mot de passe : `Mauvais123!`

**Résultat attendu** : ❌ Message d'erreur "Identifiants incorrects"

---

### TC_AUTH_003 : Connexion avec email n'existant pas

**Objectif** : Rejeter les emails non enregistrés  
**Données** : Email n'existant pas

**Résultat attendu** : ❌ Erreur + Message "Utilisateur non trouvé"

---

### TC_AUTH_004 : Connexion avec email vide

**Objectif** : Validation client-side  
**Données** : Email vide + Mot de passe valide

**Résultat attendu** : ❌ Message "Email obligatoire"

---

### TC_AUTH_005 : Connexion avec un compte inactif

**Objectif** : Empêcher la connexion des comptes supprimés  
**Données** : Compte avec `EstActif = 0`

**Résultat attendu** : ❌ Message "Compte inactif"

---

## 2. TESTS GESTION UTILISATEURS (CRUD)

### TC_USER_001 : Créer un nouvel utilisateur

**Données** :

- Nom : DUPONT
- Prénom : Jean
- Email : jean.dupont@ihec.edu.tn
- Mot de passe : SecurePass123!
- Rôle : Etudiant

**Résultat attendu** : ✅ Utilisateur créé + ID généré

---

### TC_USER_002 : Créer avec email déjà existant

**Données** : Email = `admin@ihec.edu.tn` (déjà utilisé)

**Résultat attendu** : ❌ Message "Email déjà utilisé"

---

### TC_USER_003 : Créer avec email invalide

**Données** : Email = `invalid.email`

**Résultat attendu** : ❌ Message "Format email invalide"

---

### TC_USER_004 : Créer avec mot de passe faible

**Données** : Mot de passe = `123` (< 8 caractères)

**Résultat attendu** : ❌ Message "Mot de passe minimum 8 caractères"

---

### TC_USER_005 : Modifier un utilisateur

**Données** :

- ID utilisateur existant
- Nouveau email : `nouveau.email@ihec.edu.tn`
- Nouveau rôle : Personnel

**Résultat attendu** : ✅ Utilisateur modifié

---

### TC_USER_006 : Supprimer un utilisateur (Soft Delete)

**Données** : ID = 3

**Résultat attendu** : ✅ Utilisateur marqué `EstActif = 0` (pas de suppression physique)

---

### TC_USER_007 : Vérifier que Soft Delete ne supprime pas les données

**Requête** :

```sql
SELECT * FROM Utilisateur WHERE Id = 3
```

**Résultat attendu** : ✅ Enregistrement toujours présent, `EstActif = 0`

---

## 3. TESTS GESTION MENUS (CRUD)

### TC_MENU_001 : Créer un menu

**Données** :

- Date : 20/04/2026 (future)
- Plat : Couscous Royal
- Prix : 8.50
- Places : 100

**Résultat attendu** : ✅ Menu créé

---

### TC_MENU_002 : Créer deux menus à la même date

**Données** : Même date que TC_MENU_001

**Résultat attendu** : ❌ Message "Menu existe déjà pour cette date"

---

### TC_MENU_003 : Créer avec prix zéro/négatif

**Données** : Prix = -5

**Résultat attendu** : ❌ Message "Prix doit être positif"

---

### TC_MENU_004 : Modifier un menu

**Données** :

- ID Menu existant
- Nouveau plat : Pâtes Bolognaise
- Nouveau prix : 7.50

**Résultat attendu** : ✅ Menu modifié

---

### TC_MENU_005 : Supprimer un menu (Soft Delete)

**Données** : ID Menu existant

**Résultat attendu** : ✅ Menu marqué `EstActif = 0`

---

## 4. TESTS RÉSERVATIONS

### TC_RES_001 : Réserver avec places disponibles

**Données** :

- Utilisateur : Raouf (ID=3, Étudiant)
- Menu : Lundi 17/04 (ID=1)
- Places disponibles : > 0

**Résultat attendu** : ✅ Réservation confirmée

---

### TC_RES_002 : Vérifier décrémentation des places

**Avant** : `NombrePlacesDisponibles = 100`  
**Action** : Créer réservation

**Résultat attendu** : `NombrePlacesDisponibles = 99` (trigger activé)

---

### TC_RES_003 : Impossible de réserver 2 fois le même jour

**Données** :

- User : Raouf (déjà réservé lundi)
- Menu : Lundi (même jour)

**Résultat attendu** : ❌ Message "Vous avez déjà une réservation pour cette date"

---

### TC_RES_004 : Impossible de réserver si pas de places

**Données** :

- Menu avec `NombrePlacesDisponibles = 0`

**Résultat attendu** : ❌ Message "Aucune place disponible"

---

### TC_RES_005 : Seuls les étudiants peuvent réserver

**Données** :

- Utilisateur : Admin (ID=1, rôle Admin)
- Menu : Valide

**Résultat attendu** : ❌ Message "Seuls les étudiants peuvent réserver"

---

### TC_RES_006 : Annuler une réservation

**Données** :

- ID Réservation : 1 (confirmée)
- Délai : > 24h avant le repas

**Résultat attendu** : ✅ Réservation `Statut = 'Annulee'`

---

### TC_RES_007 : Vérifier incrémention des places après annulation

**Avant** : `NombrePlacesDisponibles = 99`  
**Action** : Annuler réservation

**Résultat attendu** : `NombrePlacesDisponibles = 100` (trigger activé)

---

### TC_RES_008 : Impossible d'annuler si délai < 24h

**Données** :

- Réservation pour demain
- Délai : < 24h

**Résultat attendu** : ❌ Message "Délai d'annulation dépassé (24h minimum)"

---

## 5. TESTS INTÉGRITÉ MÉTIER

### TC_MET_001 : Vérifier l'unicité Email

**Action** : Tenter d'insérer deux utilisateurs avec même email

**Résultat attendu** : ✅ Constraint UNIQUE appliquée

---

### TC_MET_002 : Vérifier l'unicité DateMenu

**Action** : Tenter d'insérer deux menus avec même date

**Résultat attendu** : ✅ Constraint UNIQUE appliquée

---

### TC_MET_003 : Vérifier (UtilisateurId, MenuId) unique

**Action** : Tenter deux réservations identiques (même user + menu)

**Résultat attendu** : ✅ Constraint UNIQUE appliquée

---

### TC_MET_004 : Vérifier CHECK Role

**Action** : Tenter d'insérer Role invalide (ex: "SuperAdmin")

**Résultat attendu** : ❌ Violation CHECK

---

### TC_MET_005 : Vérifier CHECK Prix > 0

**Action** : Tenter Menu avec Prix = -1

**Résultat attendu** : ❌ Violation CHECK

---

## 6. TESTS LOGS & AUDIT

### TC_LOG_001 : Vérifier log création utilisateur

**Action** : Créer un nouvel utilisateur

**Résultat attendu** : ✅ Insert dans `Log_Operations`

---

### TC_LOG_002 : Vérifier log connexion

**Action** : Authentification réussie

**Résultat attendu** : ✅ Insert dans `Log_Connexions` + `Log_Operations`

---

### TC_LOG_003 : Vérifier log suppression (soft delete)

**Action** : Supprimer un utilisateur

**Résultat attendu** : ✅ Insert dans `Log_Operations` avec `EstActif: 0`

---

### TC_LOG_004 : Vérifier log réservation

**Action** : Créer une réservation

**Résultat attendu** : ✅ Insert dans `Log_Operations`

---

## 7. TESTS DE PERFORMANCE

### TC_PERF_001 : Temps de réponse login

**Action** : Authentifier un utilisateur

**Résultat attendu** : < 1 seconde

---

### TC_PERF_002 : Temps de chargement menus semaine

**Action** : Charger 7 menus + réservations

**Résultat attendu** : < 0.5 secondes

---

### TC_PERF_003 : Temps génération statistiques

**Action** : Exécuter `SP_Stats_ReservationsParJour`

**Résultat attendu** : < 2 secondes

---

## 8. TESTS DE SÉCURITÉ

### TC_SEC_001 : Mot de passe hachérisé en BD

**Vérification** : SELECT MotDePasse FROM Utilisateur

**Résultat attendu** : ✅ Pas de mots de passe en clair (hash SHA256)

---

### TC_SEC_002 : Protection SQL Injection

**Données** : Email = `' OR '1'='1`

**Résultat attendu** : ✅ Paramètres liés utilisés (pas de concaténation)

---

### TC_SEC_003 : Validation input client

**Action** : Scripts dans champs text

**Résultat attendu** : ✅ Inputs validés / échappés

---

## ✅ Matrice d'Exécution

| TC          | Nom            | Statut | Date | Notes |
| ----------- | -------------- | ------ | ---- | ----- |
| TC_AUTH_001 | Login valide   | ⏳     | -    | -     |
| TC_AUTH_002 | Mauvais MDP    | ⏳     | -    | -     |
| TC_USER_001 | Créer User     | ⏳     | -    | -     |
| TC_USER_006 | Supprimer User | ⏳     | -    | -     |
| TC_MENU_001 | Créer Menu     | ⏳     | -    | -     |
| TC_RES_001  | Réserver       | ⏳     | -    | -     |
| TC_RES_003  | Double Réserve | ⏳     | -    | -     |
| TC_RES_006  | Annuler        | ⏳     | -    | -     |
| TC_SEC_001  | Hash MDP       | ⏳     | -    | -     |

Légende : ✅ Passé | ❌ Échoué | ⏳ En cours

---

## 📝 Rapport d'Exécution

À compléter après exécution des tests.

### Résumé

- **Total Tests** : 35
- **Passés** : 0 / 35
- **Échoués** : 0 / 35
- **En Attente** : 35 / 35
- **Taux Réussite** : 0%

### Bugs Trouvés

(À remplir)

### Recommandations

(À remplir)

---

**Plan de Tests v1.0 - 17/04/2026**
