using System.Collections.ObjectModel;
using System.Reflection;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Common;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;

namespace CustomAlbums.Utilities;

public static class Il2CppExtensions
{
    public static Il2CppSystem.Collections.Generic.List<T> ToIl2Cpp<T>(this List<T> list)
        where T : IIl2CppType<T>, IObject
    {
        var il2Cpp = new Il2CppSystem.Collections.Generic.List<T>(list.Count);
        foreach (var item in list) il2Cpp.Add(item);

        return il2Cpp;
    }

    public static Il2CppSystem.Collections.Generic.List<T> ToIl2Cpp<T>(this IEnumerable<T> list)
        where T : IIl2CppType<T>, IObject
    {
        var array = list.ToArray();
        var il2Cpp = new Il2CppSystem.Collections.Generic.List<T>(array.Length);
        foreach (var item in array) il2Cpp.Add(item);

        return il2Cpp;
    }

    public static Il2CppSystem.Collections.Generic.List<T> ToIl2Cpp<T>(this ReadOnlyCollection<T> collection)
        where T : IIl2CppType<T>, IObject
    {
        var il2Cpp = new Il2CppSystem.Collections.Generic.List<T>(collection.Count);
        foreach (var item in collection) il2Cpp.Add(item);

        return il2Cpp;
    }

    // Il2Cpp collections can't hold managed strings
    public static Il2CppSystem.Collections.Generic.List<Il2CppSystem.String> ToIl2Cpp(this IEnumerable<string> list)
    {
        var array = list.ToArray();
        var il2Cpp = new Il2CppSystem.Collections.Generic.List<Il2CppSystem.String>(array.Length);
        foreach (var item in array) il2Cpp.Add(item);

        return il2Cpp;
    }

    public static Il2CppSystem.Collections.Generic.List<Il2CppSystem.String> ToIl2Cpp(this List<string> list)
        => ((IEnumerable<string>)list).ToIl2Cpp();

    public static Il2CppSystem.Collections.Generic.Dictionary<TKey, TValue> ToIl2Cpp<TKey, TValue>(
        this Dictionary<TKey, TValue> dictionary)
        where TKey : IIl2CppType<TKey>, IObject
        where TValue : IIl2CppType<TValue>, IObject
    {
        var il2Cpp = new Il2CppSystem.Collections.Generic.Dictionary<TKey, TValue>(dictionary.Count);
        foreach (var (key, value) in dictionary) il2Cpp.Add(key, value);

        return il2Cpp;
    }

    public static Il2CppSystem.Collections.Generic.Dictionary<Il2CppSystem.String, Il2CppSystem.String> ToIl2Cpp(
        this Dictionary<string, string> dictionary)
    {
        var il2Cpp = new Il2CppSystem.Collections.Generic.Dictionary<Il2CppSystem.String, Il2CppSystem.String>(dictionary.Count);
        foreach (var (key, value) in dictionary) il2Cpp.Add(key, value);

        return il2Cpp;
    }

    public static List<T> ToManaged<T>(this Il2CppSystem.Collections.Generic.List<T> list)
        where T : IIl2CppType<T>, IObject
    {
        var managed = new List<T>(list.Count);
        foreach (var item in list.Enumerate()) managed.Add(item);

        return managed;
    }

    public static Dictionary<TKey, T> ToManaged<TKey, T>(
        this Il2CppSystem.Collections.Generic.Dictionary<TKey, T> dictionary)
        where TKey : IIl2CppType<TKey>, IObject
        where T : IIl2CppType<T>, IObject
    {
        var managed = new Dictionary<TKey, T>(dictionary.Count);
        foreach (var entry in dictionary.Enumerate()) managed.Add(entry.Key, entry.Value);

        return managed;
    }

    public static void AddManagedRange(this Il2CppSystem.Collections.Generic.List<Il2CppSystem.String> il2cpp,
        IEnumerable<string> managed)
    {
        var array = managed.ToArray();
        il2cpp.Capacity += array.Length;
        foreach (var item in array) il2cpp.Add(item);
    }

    // v2 enumerators return Il2CppSystem.Boolean from MoveNext, which foreach can't use
    public static IEnumerable<T> Enumerate<T>(this Il2CppSystem.Collections.Generic.List<T> list)
        where T : IIl2CppType<T>, IObject
    {
        for (var i = 0; i < list.Count; i++) yield return list.get_Item(i);
    }

    public static IEnumerable<Il2CppSystem.Collections.Generic.KeyValuePair<TKey, TValue>> Enumerate<TKey, TValue>(
        this Il2CppSystem.Collections.Generic.Dictionary<TKey, TValue> dictionary)
        where TKey : IIl2CppType<TKey>, IObject
        where TValue : IIl2CppType<TValue>, IObject
    {
        var enumerator = dictionary.GetEnumerator();
        while (enumerator.MoveNext()) yield return enumerator.Current;
    }

    public static Il2CppSystem.Decimal ToIl2CppDecimal(this float value) => (Il2CppSystem.Decimal)(Il2CppSystem.Single)value;

    public static Il2CppSystem.Decimal ToIl2CppDecimal(this int value) => (Il2CppSystem.Int32)value;

    public static float ToFloat(this Il2CppSystem.Decimal value) => (Il2CppSystem.Single)value;

    public static int ToInt(this Il2CppSystem.Decimal value) => (Il2CppSystem.Int32)value;

    public static Il2CppArrayRank1<Il2CppSystem.String> ToIl2CppArray(this IReadOnlyList<string> strings)
    {
        var array = new Il2CppArrayRank1<Il2CppSystem.String>(strings.Count);
        for (var i = 0; i < strings.Count; i++) array[i] = strings[i];
        return array;
    }

    // v2 adds managed-typed convenience overloads; patch the real Il2Cpp method
    public static MethodBase GetGeneratedMethod(System.Type type, string name)
    {
        return type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic |
                               BindingFlags.DeclaredOnly)
            .Single(m => m.Name == name && m.GetCustomAttribute<Il2CppMethodAttribute>() != null);
    }

    public static bool TryGetValuePossibleNullKey<TKey, TValue>(
        this Il2CppSystem.Collections.Generic.Dictionary<TKey, TValue> dict, TKey key, out TValue outValue)
        where TKey : IIl2CppType<TKey>, IObject
        where TValue : IIl2CppType<TValue>, IObject
    {
        outValue = default;
        if (key == null || !dict.ContainsKey(key)) return false;
        outValue = dict.get_Item(key);
        return true;
    }
}