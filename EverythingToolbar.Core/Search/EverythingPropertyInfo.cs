namespace EverythingToolbar.Core.Search
{
    /// <summary>
    /// Immutable description of one Everything property as discovered through the SDK3 pipe
    /// (Everything3_FindPropertyW / Everything3_GetPropertyNameW and friends).
    /// </summary>
    public readonly record struct EverythingPropertyInfo(
        uint PropertyId,
        string CanonicalName,
        string DisplayName,
        uint PropertyType,
        bool IsIndexed,
        uint DefaultWidth
    );
}
