using AtArayanKelebeklerTools.Common;
using AtArayanKelebeklerTools.Dungeon.Models;
using AtArayanKelebeklerTools.GameFileData;
using AtArayanKelebeklerTools.Properties;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace AtArayanKelebeklerTools.Dungeon;

public sealed class MistsData
{
    private static IEnumerable<MistsJsonObject> _mists;

    public static int GetTier(string worldMapDataType)
    {
        var mistData = Get(worldMapDataType);
        return int.TryParse(mistData.ClusterTier, NumberStyles.Any, CultureInfo.DefaultThreadCurrentCulture, out int result) ? result : 0;
    }

    public static MistsJsonObject Get(string worldMapDataType)
    {
        var mistData = _mists.FirstOrDefault(x => x.Id == worldMapDataType);
        return mistData ?? new MistsJsonObject();
    }

    public static async Task<bool> LoadDataAsync()
    {
        var mists = await GameData.LoadDataAsync<MistsJsonObject, MistsJsonRootObject>(
            Settings.Default.MistsDataFileName,
            Settings.Default.ModifiedMistsDataFileName,
            new JsonSerializerOptions()
            {
                NumberHandling = JsonNumberHandling.AllowReadingFromString,
                ReadCommentHandling = JsonCommentHandling.Skip
            }).ConfigureAwait(false);

        _mists = mists;
        return mists.Count >= 0;
    }
}