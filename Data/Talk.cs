using Il2CppAssets.Scripts.Structs;

namespace CustomAlbums.Data;

public class Talk
{
    public int Version { get; set; } = 1;
    public Il2CppSystem.Collections.Generic.List<GameDialogArgs> English { get; set; }
    public Il2CppSystem.Collections.Generic.List<GameDialogArgs> ChineseS { get; set; }
    public Il2CppSystem.Collections.Generic.List<GameDialogArgs> ChineseT { get; set; }
    public Il2CppSystem.Collections.Generic.List<GameDialogArgs> Japanese { get; set; }
    public Il2CppSystem.Collections.Generic.List<GameDialogArgs> Korean { get; set; }

    public Il2CppSystem.Collections.Generic.Dictionary<Il2CppSystem.String, Il2CppSystem.Collections.Generic.List<GameDialogArgs>>.
        Enumerator GetEnumerator()
    {
        var dict =
            new Il2CppSystem.Collections.Generic.Dictionary<Il2CppSystem.String,
                Il2CppSystem.Collections.Generic.List<GameDialogArgs>>(5);
        dict.set_Item("English", English);
        dict.set_Item("ChineseS", ChineseS);
        dict.set_Item("ChineseT", ChineseT);
        dict.set_Item("Japanese", Japanese);
        dict.set_Item("Korean", Korean);
        return dict.GetEnumerator();
    }
}