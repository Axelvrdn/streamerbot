using System;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json.Linq;

public class CPHInline
{
    public bool Execute()
    {
        string ciderToken = CPH.GetGlobalVar<string>("ciderToken", true);
        string ciderIp = CPH.GetGlobalVar<string>("ciderIp", true) ?? "127.0.0.1";
        string ciderPort = CPH.GetGlobalVar<string>("ciderPort", true) ?? "10767";
        string ciderCountry = CPH.GetGlobalVar<string>("ciderCountry", true) ?? "FR";

        CPH.TryGetArg("rawInput", out string input);
        CPH.TryGetArg("id", out string redemptionId);
        CPH.TryGetArg("rewardId", out string rewardId);

        void Rembourser(string raison)
        {
            CPH.SendMessage($"Erreur: {raison} (points rembourses)");

            if (!string.IsNullOrWhiteSpace(rewardId) && !string.IsNullOrWhiteSpace(redemptionId))
                CPH.TwitchRedemptionCancel(rewardId, redemptionId);
        }

        if (string.IsNullOrWhiteSpace(ciderToken))
        {
            CPH.LogError("Variable globale 'ciderToken' manquante.");
            Rembourser("configuration Cider manquante");
            return false;
        }

        if (string.IsNullOrWhiteSpace(input) || !input.Contains("-"))
        {
            Rembourser("format incorrect. Utilise: Titre - Artiste");
            return false;
        }

        string[] parts = input.Split(new[] { '-' }, 2);
        string titreCible = parts[0].Trim();
        string artisteCible = parts[1].Trim();

        if (string.IsNullOrWhiteSpace(titreCible) || string.IsNullOrWhiteSpace(artisteCible))
        {
            Rembourser("titre ou artiste manquant. Utilise: Titre - Artiste");
            return false;
        }

        CPH.SendMessage($"Recherche de '{titreCible}' par {artisteCible}...");

        try
        {
            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(15);

                string urlArtist = $"https://itunes.apple.com/search?term={Uri.EscapeDataString(artisteCible)}&entity=musicArtist&limit=1&country={Uri.EscapeDataString(ciderCountry)}";
                string responseArtist = client.GetStringAsync(urlArtist).Result;
                JObject jsonArtist = JObject.Parse(responseArtist);

                if (jsonArtist["resultCount"] == null || jsonArtist["resultCount"].ToObject<int>() == 0)
                {
                    Rembourser($"artiste '{artisteCible}' introuvable");
                    return false;
                }

                string artistId = jsonArtist["results"]?[0]?["artistId"]?.ToString();
                string realArtistName = jsonArtist["results"]?[0]?["artistName"]?.ToString() ?? artisteCible;

                if (string.IsNullOrWhiteSpace(artistId))
                {
                    Rembourser($"identifiant artiste introuvable pour '{artisteCible}'");
                    return false;
                }

                string urlCatalog = $"https://itunes.apple.com/lookup?id={artistId}&entity=song&limit=200&country={Uri.EscapeDataString(ciderCountry)}";
                string responseCatalog = client.GetStringAsync(urlCatalog).Result;
                JObject jsonCatalog = JObject.Parse(responseCatalog);

                string trackId = null;
                string trackNameFound = null;

                foreach (var item in jsonCatalog["results"])
                {
                    if (item["wrapperType"]?.ToString() != "track")
                        continue;

                    string currentTitle = item["trackName"]?.ToString();
                    if (!string.IsNullOrWhiteSpace(currentTitle) && currentTitle.Equals(titreCible, StringComparison.OrdinalIgnoreCase))
                    {
                        trackId = item["trackId"]?.ToString();
                        trackNameFound = currentTitle;
                        break;
                    }
                }

                if (string.IsNullOrWhiteSpace(trackId))
                {
                    Rembourser($"titre '{titreCible}' introuvable chez {realArtistName}");
                    return false;
                }

                string playUrl = $"http://{ciderIp}:{ciderPort}/api/v1/playback/play-next";

                client.DefaultRequestHeaders.Clear();
                client.DefaultRequestHeaders.Add("app-token", ciderToken);
                client.DefaultRequestHeaders.Add("Authorization", ciderToken);
                client.DefaultRequestHeaders.Add("Origin", $"http://{ciderIp}:{ciderPort}");
                client.DefaultRequestHeaders.Add("User-Agent", "StreamerBot/1.0");

                string jsonBody = $"{{\"id\": \"{trackId}\", \"type\": \"songs\"}}";
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                var responseCider = client.PostAsync(playUrl, content).Result;

                if (!responseCider.IsSuccessStatusCode)
                {
                    CPH.LogWarn($"Erreur Cider: {(int)responseCider.StatusCode} {responseCider.ReasonPhrase}");
                    Rembourser($"Cider a refuse la demande ({responseCider.StatusCode})");
                    return false;
                }

                CPH.SendMessage($"OK: {trackNameFound} ({realArtistName}) ajoute a la file d'attente");

                if (!string.IsNullOrWhiteSpace(rewardId) && !string.IsNullOrWhiteSpace(redemptionId))
                    CPH.TwitchRedemptionFulfill(rewardId, redemptionId);

                return true;
            }
        }
        catch (Exception ex)
        {
            CPH.LogError($"Erreur demande-musique-cider: {ex}");
            Rembourser("erreur technique interne");
            return false;
        }
    }
}
