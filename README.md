# CampusFlow — Gestion des étudiants

CampusFlow est une application mobile développée avec **.NET MAUI** permettant à une administration de gérer ses étudiants depuis une interface moderne et responsive.

L'application utilise une base de données locale SQLite et intègre des fonctionnalités natives du téléphone : sélection de photos, envoi d'e-mails et notifications Android.

## Fonctionnalités

### Gestion des étudiants

- Ajout d'un étudiant
- Modification après sélection dans la liste
- Suppression avec confirmation
- Affichage dynamique dans une `CollectionView`
- Recherche par nom, prénom ou matricule
- Stockage local avec SQLite

### Informations enregistrées

- Matricule auto-incrémenté
- Nom
- Prénom
- Adresse e-mail
- Âge entre 18 et 30 ans
- Sexe : Homme ou Femme
- Photo JPG ou PNG

### Sélection et modification

Lorsqu'un étudiant est sélectionné dans la liste, l'application ouvre le formulaire et charge automatiquement :

- son nom et son prénom ;
- son adresse e-mail ;
- son âge dans le `Picker` ;
- son sexe dans le `RadioButton` ;
- sa photo.

### Convocation par e-mail

- Sélection multiple avec des `CheckBox`
- Choix de la date de convocation
- Refus automatique des samedis et dimanches
- Ouverture de l'application native d'e-mail avec MAUI Essentials
- Ajout automatique des étudiants sélectionnés comme destinataires

Message généré :

```text
Cher(e) étudiant(e),

Vous êtes invité(e) à vous présenter à l’administration le [date] à 9h00.

Bien à vous.
```

### Notification hebdomadaire

Une notification Android est planifiée chaque lundi à 10 h. Elle affiche :

- le nombre total d'étudiants ;
- leur moyenne d'âge.

L'application demande la permission d'afficher les notifications sur Android 13 et les versions ultérieures.

## Technologies utilisées

- .NET 10
- .NET MAUI
- C#
- XAML
- SQLite
- `sqlite-net-pcl`
- MAUI Essentials
- Android AlarmManager et notifications natives
- Injection de dépendances

## Structure du projet

```text
GestionEtudiants/
├── Models/
│   └── Etudiant.cs
├── Services/
│   ├── EtudiantDatabase.cs
│   └── INotificationScheduler.cs
├── Platforms/
│   └── Android/
│       └── AndroidNotificationScheduler.cs
├── Resources/
│   └── Styles/
├── HomePage.xaml
├── MainPage.xaml
├── ListeEtudiantsPage.xaml
├── RootFlyoutPage.cs
├── App.xaml
└── MauiProgram.cs
```

## Prérequis

- Windows 10 ou Windows 11
- Visual Studio avec la charge de travail **Développement d’interface utilisateur d’application multiplateforme .NET**
- SDK .NET 10
- Android SDK
- Émulateur Android ou téléphone avec le débogage USB activé

## Installation

Cloner le dépôt :

```powershell
git clone https://github.com/VOTRE-UTILISATEUR/VOTRE-DEPOT.git
cd VOTRE-DEPOT\GestionEtudiants
```

Restaurer les dépendances :

```powershell
dotnet restore
```

Compiler la version Android :

```powershell
dotnet build -f net10.0-android
```

## Exécution avec Visual Studio

1. Ouvrir `GestionEtudiants.csproj`.
2. Choisir un émulateur ou un téléphone Android dans la barre supérieure.
3. Cliquer sur **Démarrer**.
4. Accepter la permission de notification lors de la première ouverture.

## Scénario de démonstration

1. Ajouter plusieurs étudiants avec des photos et des adresses e-mail.
2. Ouvrir la liste et toucher une fiche pour charger automatiquement le formulaire.
3. Modifier les informations de l'étudiant.
4. Supprimer un étudiant et confirmer l'opération.
5. Cocher plusieurs étudiants dans la liste.
6. Choisir un jour ouvrable et lancer une convocation par e-mail.
7. Choisir un samedi ou un dimanche pour montrer le contrôle de la date.

## Remarque sur le champ e-mail

Le champ `Email` a été ajouté au modèle, car il est indispensable pour envoyer les convocations, même s'il ne figure pas dans le tableau initial des champs du sujet.

## Auteur

Projet réalisé dans le cadre du module **Développement des Applications Mobiles**.

## Licence

Projet pédagogique destiné à un usage académique.
