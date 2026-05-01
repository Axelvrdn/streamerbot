# Sécurité des tokens

Les tokens, clés API et secrets OAuth ne doivent jamais être publiés dans GitHub.

## À ne pas commiter

- Tokens Cider.
- Client secret Spotify.
- Refresh token Spotify.
- Webhooks Discord privés.
- Fichiers `.env`.
- Exports Streamer.bot contenant des secrets en clair.

## Fichiers de configuration

- `.env.example` : fichier modèle, commitable, sans vraie valeur secrète.
- `.env` : fichier local, ignoré par Git, réservé aux vraies valeurs.
- Variables globales Streamer.bot : endroit utilisé par les scripts actuels à l'exécution.

## Bonnes pratiques

- Utiliser des variables globales Streamer.bot persistantes.
- Mettre seulement des valeurs d'exemple dans le repo.
- Vérifier les exports Streamer.bot avant publication.
- Révoquer immédiatement un token publié par erreur.
- Ne pas partager de capture d'écran contenant des secrets.

## Si un secret a déjà été publié

1. Révoquer le token depuis le service concerné.
2. Générer un nouveau token.
3. Mettre à jour Streamer.bot localement.
4. Supprimer le secret du fichier.
5. Si le secret a été poussé sur GitHub, considérer qu'il est compromis même après suppression.
