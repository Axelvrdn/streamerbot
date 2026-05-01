# Demande musique Spotify

Script prévu, pas encore implémenté.

## Objectif

Permettre à un viewer de demander une musique Spotify depuis Twitch et de l'ajouter à la file d'attente du compte du streamer.

## Contraintes techniques

- Spotify OAuth obligatoire.
- Compte Spotify Premium requis pour contrôler la lecture.
- Stockage sécurisé du refresh token.
- Gestion des quotas API Spotify.
- Gestion des titres introuvables, explicites ou bloqués.

## Fonctions prévues

- Recherche `Titre - Artiste`.
- Ajout à la file d'attente Spotify.
- Commande `!song`.
- Vote chat pour skip.
- Liste noire d'artistes ou titres.
- Cooldown par viewer.
