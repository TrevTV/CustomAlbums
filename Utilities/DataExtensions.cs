using CustomAlbums.Data;
using Il2CppAssets.Scripts.PeroTools.Nice.Interface;
using CustomAlbums.Utilities;

namespace CustomAlbums.Utilities;

internal static class DataExtensions
{
    /// <summary>
    ///     Gets the uid field of the IData object.
    /// </summary>
    /// <param name="data">The IData object.</param>
    /// <returns>The uid or an empty string if not found.</returns>
    public static string GetUid(this IData data)
    {
        var uidField = data.fields.get_Item("uid");
        return uidField == null ? string.Empty : VariableUtils.GetResult<Il2CppSystem.String>(uidField);
    }

    /// <summary>
    ///     Gets the index of a chart in an IData list by its uid and difficulty.
    /// </summary>
    /// <param name="dataList">The IData list.</param>
    /// <param name="uid">The uid of the chart.</param>
    /// <param name="difficulty">The difficulty of the chart.</param>
    /// <returns>The index of the chart in the list, or -1 if not found.</returns>
    public static int GetIndexByUid(this Il2CppSystem.Collections.Generic.List<IData> dataList, string uid,
        int difficulty)
    {
        var i = 0;
        var fullUid = $"{uid}_{difficulty}";

        // For loop doesn't work here
        foreach (var data in dataList.Enumerate())
        {
            if (data.GetUid() == fullUid) return i;

            i++;
        }

        return -1;
    }

    /// <summary>
    ///     Gets the IData object from a list by its uid and difficulty.
    /// </summary>
    /// <param name="dataList">The IData list.</param>
    /// <param name="uid">The uid of the chart.</param>
    /// <param name="difficulty">The difficulty of the chart.</param>
    /// <returns>The IData object, or null if not found.</returns>
    public static IData GetIDataByUid(this Il2CppSystem.Collections.Generic.List<IData> dataList, string uid,
        int difficulty)
    {
        var fullUid = $"{uid}_{difficulty}";

        foreach (var data in dataList.Enumerate())
            if (data.GetUid() == fullUid)
                return data;

        return null;
    }

    public static ChartSave ToChartSave(this IData data)
    {
        return new ChartSave
        {
            Evaluate = VariableUtils.GetResult<Il2CppSystem.Int32>(data.fields.get_Item("evaluate")),
            Score = VariableUtils.GetResult<Il2CppSystem.Int32>(data.fields.get_Item("score")),
            Combo = VariableUtils.GetResult<Il2CppSystem.Int32>(data.fields.get_Item("combo")),
            Accuracy = VariableUtils.GetResult<Il2CppSystem.Single>(data.fields.get_Item("accuracy")),
            AccuracyStr = VariableUtils.GetResult<Il2CppSystem.String>(data.fields.get_Item("accuracyStr")),
            Clear = VariableUtils.GetResult<Il2CppSystem.Single>(data.fields.get_Item("clear"))
        };
    }
}