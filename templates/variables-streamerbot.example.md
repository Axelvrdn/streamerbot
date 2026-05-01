# Exemple de variables Streamer.bot

Ce fichier documente les variables à créer dans Streamer.bot. Ne mets pas tes vraies valeurs dans ce fichier.

## Cider

| Variable | Valeur exemple |
| --- | --- |
| `ciderToken` | `REMPLACE_PAR_TON_TOKEN_CIDER` |
| `ciderIp` | `127.0.0.1` |
| `ciderPort` | `10767` |
| `ciderCountry` | `FR` |

## Exemple de code temporaire

```csharp
public class CPHInline
{
    public bool Execute()
    {
        CPH.SetGlobalVar("ciderToken", "REMPLACE_PAR_TON_TOKEN_CIDER", true);
        CPH.SetGlobalVar("ciderIp", "127.0.0.1", true);
        CPH.SetGlobalVar("ciderPort", "10767", true);
        CPH.SetGlobalVar("ciderCountry", "FR", true);
        return true;
    }
}
```
