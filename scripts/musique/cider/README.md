# Demande musique Cider

Script Streamer.bot permettant à un viewer de demander une musique via Twitch et de l'ajouter à la file d'attente Cider.

## Fichier

```text
scripts/musique/cider/demande-musique-cider.cs
```

## Entrée attendue

```text
Titre - Artiste
```

Exemple :

```text
Instant Crush - Daft Punk
```

## Variables globales

- `ciderToken` : obligatoire.
- `ciderIp` : optionnel, défaut `127.0.0.1`.
- `ciderPort` : optionnel, défaut `10767`.
- `ciderCountry` : optionnel, défaut `FR`.

Voir `docs/CONFIGURATION_VARIABLES.md`.

## Comportement

- Recherche l'artiste via l'API iTunes.
- Récupère les titres associés.
- Cherche une correspondance exacte du titre.
- Envoie le morceau à Cider via `/api/v1/playback/play-next`.
- Valide la récompense Twitch si la demande réussit.
- Rembourse la récompense Twitch si la demande échoue.

## Limites connues

- La recherche demande un titre assez exact.
- Le catalogue iTunes peut ne pas refléter exactement la bibliothèque Cider.
- Cider doit être lancé et son API locale accessible.
