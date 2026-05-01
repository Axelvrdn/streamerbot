# Scripts Streamer.bot pour Twitch

Ce dépôt regroupe des scripts, guides et exports Streamer.bot utilisés pour enrichir les lives Twitch.

L'objectif est de garder une base propre, documentée et facile à réinstaller : scripts C# lisibles, fichiers d'import Streamer.bot, exemples de configuration et idées de futures interactions.

## Contenu

- `scripts/` : scripts C# lisibles à copier dans une action Streamer.bot.
- `imports-streamerbot/` : emplacements pour les exports Streamer.bot prêts à importer.
- `docs/` : guides d'installation, configuration, sécurité et idées de scripts.
- `templates/` : modèles de variables et de récompenses Twitch.

## Scripts disponibles

| Script | Statut | Description |
| --- | --- | --- |
| Demande musique Cider | Disponible | Ajoute une musique dans Cider depuis une récompense Twitch au format `Titre - Artiste`. |
| Demande musique Spotify | Prévu | Version Spotify avec OAuth et contrôle de lecture. |

## Installation rapide

1. Ouvrir Streamer.bot.
2. Créer une action dans `Actions & Queues > Actions`.
3. Ajouter une sub-action `C# > Execute C# Code`.
4. Copier le contenu du script voulu depuis `scripts/`.
5. Configurer les variables globales décrites dans `docs/CONFIGURATION_VARIABLES.md`.
6. Ajouter un trigger Twitch, une commande ou une récompense de points de chaîne.
7. Tester depuis l'historique d'actions Streamer.bot.

Voir le guide complet : `docs/INSTALLATION_STREAMERBOT.md`.

## Imports Streamer.bot

Streamer.bot permet d'exporter des actions complètes sous forme de code d'import UUEncoded. Ces exports peuvent contenir les actions, triggers, commandes, queues, timers et clients/serveurs WebSocket.

Les exports prêts à importer seront placés dans `imports-streamerbot/`. Pour l'instant, le dépôt contient surtout les scripts lisibles et la documentation. Un vrai fichier d'import doit être généré depuis Streamer.bot après configuration de l'action.

## Sécurité

Ne jamais publier de token, clé API, client secret OAuth ou fichier de configuration privé.

Le script Cider utilise maintenant des variables globales Streamer.bot comme `ciderToken` au lieu d'un token écrit directement dans le code.

Le dépôt contient `.env.example` comme modèle commitable. Le fichier `.env` local est ignoré par Git et doit contenir les vraies valeurs uniquement sur ta machine.

Important : Streamer.bot ne lit pas automatiquement `.env`. Pour les scripts actuels, il faut reporter les valeurs dans les variables globales Streamer.bot.

Voir `docs/SECURITE_TOKENS.md`.

## Roadmap

- Ajouter un export Streamer.bot complet pour la demande musicale Cider.
- Ajouter un script Spotify.
- Ajouter un système de vote chat pour skip.
- Ajouter des scripts OBS, Discord, Speaker.bot et mini-jeux chat.
- Documenter chaque script avec ses variables, triggers et limites.
