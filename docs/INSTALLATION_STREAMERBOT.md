# Installation Streamer.bot

Ce guide explique comment installer un script de ce dépôt dans Streamer.bot.

## Prérequis

- Streamer.bot installé et connecté à Twitch.
- Une action Streamer.bot dédiée au script.
- Les variables globales nécessaires au script.
- Pour les demandes musicales : l'application musicale doit être ouverte et accessible.

## Méthode 1 : copier un script C#

1. Ouvrir Streamer.bot.
2. Aller dans `Actions & Queues > Actions`.
3. Clic droit dans la liste des actions, puis `Add`.
4. Donner un nom clair, par exemple `Musique - Demande Cider`.
5. Sélectionner l'action créée.
6. Clic droit dans les sub-actions.
7. Ajouter `C# > Execute C# Code`.
8. Copier le contenu du fichier `.cs` depuis `scripts/`.
9. Compiler le code dans Streamer.bot.
10. Ajouter le trigger adapté : commande Twitch, récompense de points de chaîne, bouton Deck ou autre.

## Méthode 2 : importer un export Streamer.bot

1. Ouvrir Streamer.bot.
2. Cliquer sur `Import` dans la barre supérieure.
3. Coller le contenu d'un fichier `*.import.txt` depuis `imports-streamerbot/`.
4. Vérifier les éléments inclus dans l'import.
5. Désactiver l'écrasement si tu veux garder une action existante du même nom.
6. Cliquer sur `Import`.
7. Configurer les variables privées après import.

## Récompense Twitch recommandée

Pour une demande musicale, créer une récompense Twitch avec entrée utilisateur obligatoire.

Format conseillé :

```text
Titre - Artiste
```

Exemple :

```text
Instant Crush - Daft Punk
```

Le script peut valider ou rembourser automatiquement la récompense si `rewardId` et `id` sont fournis par le trigger Streamer.bot.

## Debug

Utiliser `Actions & Queues > Action History` pour inspecter :

- les variables disponibles au lancement ;
- les variables après exécution ;
- les erreurs de compilation ;
- les logs écrits par `CPH.LogInfo`, `CPH.LogWarn` ou `CPH.LogError`.
