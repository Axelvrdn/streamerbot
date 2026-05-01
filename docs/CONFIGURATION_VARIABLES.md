# Configuration des variables

Les scripts partagés dans ce dépôt évitent de stocker les secrets directement dans le code. Les valeurs sensibles doivent être configurées dans Streamer.bot avec des variables globales persistantes.

Le fichier `.env.example` sert de modèle. Le fichier `.env` local est ignoré par Git et peut servir d'aide-mémoire pour tes vraies valeurs, mais Streamer.bot ne le lit pas automatiquement.

## Variables Cider

| Variable | Obligatoire | Exemple | Description |
| --- | --- | --- | --- |
| `ciderToken` | Oui | `ton-token-cider` | Token d'accès à l'API locale Cider. |
| `ciderIp` | Non | `127.0.0.1` | Adresse IP de Cider. Valeur par défaut : `127.0.0.1`. |
| `ciderPort` | Non | `10767` | Port de l'API Cider. Valeur par défaut : `10767`. |
| `ciderCountry` | Non | `FR` | Pays utilisé pour la recherche iTunes. Valeur par défaut : `FR`. |

## Créer une variable globale

Depuis une action Streamer.bot, tu peux utiliser une sub-action de variable globale ou exécuter temporairement un code C# de configuration.

Exemple C# temporaire :

```csharp
public class CPHInline
{
    public bool Execute()
    {
        CPH.SetGlobalVar("ciderToken", "REMPLACE_PAR_TON_TOKEN", true);
        CPH.SetGlobalVar("ciderIp", "127.0.0.1", true);
        CPH.SetGlobalVar("ciderPort", "10767", true);
        CPH.SetGlobalVar("ciderCountry", "FR", true);
        return true;
    }
}
```

Après exécution, supprime ou désactive cette action de configuration pour éviter d'afficher le token dans le code.

## Variables fournies par les triggers

Selon le trigger Streamer.bot, les scripts peuvent utiliser :

- `rawInput` : texte saisi par le viewer ou la commande.
- `id` : identifiant de la rédemption Twitch.
- `rewardId` : identifiant de la récompense Twitch.

Le script Cider utilise `CPH.TryGetArg()` pour récupérer ces valeurs proprement.
