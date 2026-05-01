# Services de musique

Ce dépôt vise à supporter plusieurs services musicaux utilisés pendant les lives.

## Cider

Statut : disponible.

Cider est prioritaire car il expose une API locale permettant d'ajouter un morceau dans la file d'attente depuis Streamer.bot.

Limites actuelles :

- recherche basée sur l'API iTunes ;
- correspondance exacte du titre ;
- nécessite un token Cider valide ;
- nécessite que Cider soit lancé et accessible localement.

## Spotify

Statut : prévu.

Spotify demandera une intégration plus lourde :

- création d'une application Spotify Developer ;
- OAuth ;
- stockage sécurisé du refresh token ;
- compte Spotify Premium pour contrôler la lecture ;
- gestion des quotas et erreurs API.

Fonctions prévues :

- recherche de titre ;
- ajout en file d'attente ;
- affichage du titre en cours ;
- vote du chat pour skip ;
- blocage d'artistes ou titres interdits.

## YouTube Music

Statut : à étudier.

YouTube Music n'offre pas une API de contrôle aussi directe pour ce cas d'usage. Une intégration fiable passerait probablement par un outil tiers, un navigateur contrôlé localement ou une autre application intermédiaire.

## Apple Music officiel

Statut : à étudier.

L'API officielle Apple Music est utile pour la recherche/catalogue, mais le contrôle local de lecture dépend du client utilisé. Pour ce dépôt, Cider reste l'option Apple Music la plus pratique.
