using CustomAlbums.Data;
using Il2CppGameLogic;
using Il2CppPeroPeroGames.GlobalDefines;
using Decimal = Il2CppSystem.Decimal;

namespace CustomAlbums.Utilities;

public static class ConfigDataExtensions
{
    public static bool IsAprilFools(this NoteConfigData config)
    {
        return config.prefab_name.EndsWith("_fool");
    }

    // v2 enums are structs whose Equals goes through IL2CPP; compare the underlying values instead
    public static bool Is(this NoteType value, NoteType other) => (uint)value == (uint)other;

    public static bool Is(this Il2Cpp.DifficultyFilterDefines value, Il2Cpp.DifficultyFilterDefines other) => (int)value == (int)other;

    public static NoteType GetNoteType(this NoteConfigData config)
    {
        return (NoteType)config.type;
    }

    public static bool IsAnyScene(this NoteConfigData config)
    {
        return config.scene == "0";
    }

    public static bool IsAnyPathway(this NoteConfigData config)
    {
        return config.pathway == 0 && config.score == 0 && config.fever == 0 && config.damage == 0;
    }

    public static bool IsPhase2BossGear(this NoteConfigData config)
    {
        return config.GetNoteType().Is(NoteType.Block) && config.boss_action.EndsWith("_atk_2");
    }

    public static bool IsAnySpeed(this NoteConfigData config)
    {
        return config.GetNoteType().Is(NoteType.Boss)
               || config.GetNoteType().Is(NoteType.None)
               || config.ibms_id == "16"
               || config.ibms_id == "17";
    }

    /// <summary>
    ///     Converts a <see cref="ProcessedNote" /> to a <see cref="MusicConfigData" /> Il2Cpp struct.
    /// </summary>
    public static MusicConfigData ToMusicConfigData(this ProcessedNote note)
    {
        var config = Interop.CreateTypeValue<MusicConfigData>();
        config.id = note.Id;
        config.time = ((float)note.Time).ToIl2CppDecimal();
        config.note_uid = note.NoteUid;
        config.length = ((float)note.Length).ToIl2CppDecimal();
        config.pathway = note.Pathway;
        config.blood = note.Blood;

        return config;
    }
}