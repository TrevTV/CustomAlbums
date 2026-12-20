namespace CustomAlbums.Utilities;

public class Interop
{
    /// <summary>
    ///     A workaround to a memory corruption issue of creating Il2CppSystem.TypeValue types using C#'s <c>new</c> operator.
    ///     This will likely be deleted/become deprecated in the future.
    /// </summary>
    /// <typeparam name="T">An Il2CppSystem.TypeValue type</typeparam>
    /// <returns>A new object of type T</returns>
    public static T CreateTypeValue<T>() where T : struct
    {
        // Value types are plain structs in Il2CppInterop v2
        return default;
    }
}