# 🏥 HospitalApp

> Plateforme web d'enregistrement de patients pour hôpital, développée en **ASP.NET MVC** avec espace sécurisé pour les médecins.

---

## 📋 Description

**HospitalApp** est une application web développée dans le cadre d'un projet académique (M2 Génie Informatique / TIC). Elle permet de digitaliser la gestion des patients dans un environnement hospitalier en remplaçant les fichiers papier par une solution centralisée et sécurisée.

### Fonctionnalités principales

| Espace | Accès | Fonctionnalités |
|---|---|---|
| 🌐 **Public** | Sans connexion | Enregistrement d'un nouveau patient |
| 👨‍⚕️ **Médecin** | Connexion requise | Voir la liste et le détail des patients enregistrés |


---

## 🛠️ Technologies utilisées

- **Framework** : ASP.NET MVC (.NET Framework / .NET Core)
- **Langage** : C#
- **Base de données** : SQL Server (LocalDB)
- **ORM** : Entity Framework
- **Authentification** : ASP.NET Identity
- **Frontend** : Razor Views, Bootstrap
- **IDE recommandé** : Visual Studio 2019 / 2022

---

## ⚙️ Prérequis

Avant de lancer le projet, assure-toi d'avoir installé :

- [Visual Studio 2019 ou 2022](https://visualstudio.microsoft.com/) avec le workload **ASP.NET and web development**
- [.NET SDK](https://dotnet.microsoft.com/download) (version compatible avec le projet)
- **SQL Server LocalDB** (inclus avec Visual Studio)
- [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/fr-fr/sql/ssms/download-sql-server-management-studio-ssms) *(optionnel, pour inspecter la base)*

---

## 🚀 Installation et lancement

### 1. Cloner le repository

```bash
git clone https://github.com/jenniferzemta/HospitalApp.git
cd HospitalApp
```

### 2. Ouvrir le projet

Ouvre le fichier solution dans Visual Studio :

```
HospitalApp.slnx
```

### 3. Restaurer les packages NuGet

Dans Visual Studio :
> **Outils** → **Gestionnaire de package NuGet** → **Restaurer les packages NuGet**

Ou via le terminal :

```bash
dotnet restore
```

### 4. Configurer la chaîne de connexion

Dans le fichier `Web.config` (ou `appsettings.json` selon ta version), vérifie la chaîne de connexion :

```xml
<!-- Web.config -->
<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\HospitalApp.mdf;Integrated Security=True"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

```json
// appsettings.json (.NET Core)
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=HospitalApp;Trusted_Connection=True;"
  }
}
```

### 5. Appliquer les migrations Entity Framework

Dans la **Console du Gestionnaire de package** (Visual Studio → Outils → Gestionnaire de package NuGet → Console) :

```powershell
Update-Database
```

> Cela crée automatiquement la base de données et les tables nécessaires.

### 6. Lancer l'application

Appuie sur **F5** ou clique sur le bouton ▶️ **IIS Express** dans Visual Studio.

L'application s'ouvre automatiquement dans ton navigateur à l'adresse :

```
https://localhost:XXXX
```

---

## 🔐 Comptes de connexion par défaut

> Ces comptes sont créés automatiquement au premier lancement via le **Seed** de la base de données.

### Compte Médecin (exemple)

| Champ | Valeur |
|---|---|
| **Email** |mbarga@hopital.com |
| **Mot de passe** | Mbarga@1234 |


> ⚠️ **Important** : Change ces mots de passe en production.

---

## 📁 Structure du projet

```
HospitalApp/
│
├── Controllers/
│   ├── HomeController.cs        # Page d'accueil + enregistrement public
│   ├── PatientController.cs     # Gestion des patients
│   ├── MedecinController.cs     # Espace médecin
│   ├── AdminController.cs       # Espace administrateur
│   
│
├── Models/
│   ├── Patient.cs               # Modèle patient
│   ├── Medecin.cs               # Modèle médecin
│   ├── Consultation.cs          # Modèle consultation
│   └── ApplicationDbContext.cs  # Contexte Entity Framework
│
├── Views/
│   ├── Home/                    # Page d'accueil + formulaire public
│   ├── Patient/                 # Liste, détail, création
│   ├── Medecin/                 # Dashboard médecin
│   ├── Admin/                   # Interface admin

├── Migrations/                  # Migrations Entity Framework
├── App_Start/                   # Configuration des routes et Identity
├── Web.config                   # Configuration générale
└── README.md
```

---

## 📸 Aperçu des interfaces

| Page | Description |
|---|---|
| `/` | Formulaire d'enregistrement patient (public) |
| `/Patient/Index` | Liste de tous les patients enregistrés |
| `/Patient/Details/ | Détail d'un patient |


---

## 👨‍💻 Auteur

ZEMTA  — Étudiant en M1 Génie Informatique / TIC  
Enseignant encadrant : MR HENDRIGUE NKOLO Joseph
Module : *Session normale ASP.NET MVC*

