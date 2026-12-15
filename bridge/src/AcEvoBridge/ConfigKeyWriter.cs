using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace AcEvoBridge;

/// <summary>Change une touche dans le texte de bridge.json sans toucher au reste : commentaires, ordre et mise en page.</summary>
internal static class ConfigKeyWriter
{
    private static readonly byte[] Bom = [0xEF, 0xBB, 0xBF];

    /// <summary>Renvoie le nouveau contenu. Lève JsonException ou FormatException si le fichier est fautif.</summary>
    public static byte[] SetKey(byte[] file, string slot, string key)
    {
        var start = file.AsSpan().StartsWith(Bom) ? Bom.Length : 0;
        var json = file.AsSpan(start);
        var places = Find(json, slot);
        var value = $"\"{JsonEncodedText.Encode(key, JavaScriptEncoder.UnsafeRelaxedJsonEscaping)}\"";

        if (places.Values.Count > 0)
        {
            // Emplacement écrit deux fois : toutes les valeurs changent, pour qu'aucune n'induise en erreur.
            var result = file;
            foreach (var (from, to) in Enumerable.Reverse(places.Values))
            {
                result = Replace(result, start + from, start + to, value);
            }

            return result;
        }

        var entry = $"\"{slot}\": {value}";
        return places.Keys is { } keys
            ? Replace(file, start + keys, start + keys, places.KeysEmpty ? $"\n    {entry}\n  " : $"\n    {entry},")
            : Replace(file, start + places.Root, start + places.Root, $"\n  \"keys\": {{\n    {entry}\n  }}{(places.RootEmpty ? "\n" : ",")}");
    }

    private static byte[] Replace(byte[] source, int from, int to, string text) =>
        [.. source.AsSpan(0, from), .. Encoding.UTF8.GetBytes(text), .. source.AsSpan(to)];

    /// <summary>Positions, en octets. Root et Keys : juste après l'accolade ouvrante.</summary>
    private sealed record Places(int Root, bool RootEmpty, int? Keys, bool KeysEmpty, List<(int From, int To)> Values);

    private static Places Find(ReadOnlySpan<byte> json, string slot)
    {
        var reader = new Utf8JsonReader(json, new JsonReaderOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
        if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject)
        {
            throw new FormatException("la configuration doit être un objet { … }");
        }

        var places = new Places((int)reader.BytesConsumed, true, null, true, []);
        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            places = places with { RootEmpty = false };
            var isKeys = reader.GetString() == "keys";
            reader.Read();
            if (!isKeys)
            {
                reader.Skip();
                continue;
            }

            if (reader.TokenType != JsonTokenType.StartObject)
            {
                throw new FormatException("« keys » doit être un objet { … }");
            }

            // Section écrite deux fois : la dernière compte, comme à la lecture.
            places = places with { Keys = (int)reader.BytesConsumed, KeysEmpty = true, Values = [] };
            while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
            {
                places = places with { KeysEmpty = false };
                var isSlot = reader.GetString() == slot;
                reader.Read();
                var from = (int)reader.TokenStartIndex;
                reader.Skip();
                if (isSlot)
                {
                    places.Values.Add((from, (int)reader.BytesConsumed));
                }
            }
        }

        return places;
    }
}
