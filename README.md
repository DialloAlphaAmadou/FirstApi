<<<<<<< HEAD
#Langage C#   21/09/2025
https://www.youtube.com/watch?v=uHUkndqnHAg&list=PLrSOXFDHBtfGBHAMEg9Om9nF_7R7h5mO7
https://dyma.fr/formations/csharp-et-dotnet?campaignId=22795711356&device=c&utm_source=google&gad_source=2&gad_campaignid=22805258542&gclid=Cj0KCQjwxL7GBhDXARIsAGOcmIMzgPyKYuFO8HBLFUjwRkYq9eDNlvGRjX8pzVv-vNX7HIH-ISdcEFEaAkGSEALw_wcB

##Introduction
$dotnet –version
&dotnet new console -o FirstApp
$cd FirstApp
$dotnet run
$dotnet publish
Les méthodes
Console.WriteLine("Hello, Alpha Amadou Diallo"); // Écrire 
Console.Clear(); // Effacer 
Console.Read(); // Lire

##Installer PostgreSQL - 09/10/2025
pgAdmin : l’outil graphique pour gérer ta base de données.
$psql -U postgres
\l : Liste toutes les bases
\c nom_db : Se connecter à une base
\dt : Lister les tables de la base connectée
\d table : Détails d’une table
\du : Lister les utilisateurs (rôles)
\q : Quitter psql

$$$$$$
INSERT INTO "Users" ("Name", "FirstName", "Email", "Phone", "CreatedAt", "IsActive")
VALUES ('Diallo', 'Alpha Amadou', 'dialloalpha@beta.com', '4182900160', now(), true);

$$$$$
SELECT * FROM "Users";

$$$$$
UPDATE Users 
SET Name = 'Alpha Diallo', UpdatedAt = '2025-10-10 23:20' WHERE Id = 1;

#ASP.NET Core
1-	Creation du projet 
$dotnet new webapi -n FirstApi
$cd FirstApi
2-	Ajout de Entity Framework Core + PostgreSQL provider
$dotnet add package Microsoft.EntityFrameworkCore.Tools
$dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL

##Migrations

###Installer l’outil dotnet-ef globalement
$dotnet tool install --global dotnet-ef

###Créer le script de création des tables à partir du code
$dotnet ef migrations add InitialCreate 

###Liste les migrations existantes
$dotnet ef migrations list

###Supprimer la derniere migration
$dotnet ef migrations remove

###Applique les scripts à la base PostgreSQL
$dotnet ef database update

###Supprime la base (utile pour repartir à zéro)
$dotnet ef database drop



#Blazor WebAssembly
$dotnet new blazorwasm -n FirstWeb

=======
# FirstApi
First Api ASP.NET
>>>>>>> 2676680fc386fe7ffc3ab73acaa667827cc8990d
