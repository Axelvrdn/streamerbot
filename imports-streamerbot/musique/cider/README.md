# Import Streamer.bot Cider

Ce dossier est prévu pour recevoir l'export Streamer.bot complet du script de demande musicale Cider.

## Fichier prévu

```text
demande-musique-cider.import.txt
```

## Pourquoi le fichier n'est pas encore complet

Un vrai import Streamer.bot doit être généré depuis l'application après configuration de l'action, des triggers, commandes, queues et sub-actions.

La procédure recommandée :

1. Créer l'action dans Streamer.bot.
2. Coller le script C# depuis `scripts/musique/cider/demande-musique-cider.cs`.
3. Ajouter le trigger Twitch souhaité.
4. Tester l'action.
5. Clic droit sur l'action, puis `Add to Export`.
6. Ouvrir `Export`.
7. Renseigner nom, auteur, version et description.
8. Exporter vers un fichier.
9. Placer le contenu dans `demande-musique-cider.import.txt`.

Avant publication, vérifier que l'export ne contient aucun token privé.
