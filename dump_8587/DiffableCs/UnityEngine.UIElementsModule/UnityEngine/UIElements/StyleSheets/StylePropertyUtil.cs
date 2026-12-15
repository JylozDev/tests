namespace UnityEngine.UIElements.StyleSheets;

[Extension]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal static class StylePropertyUtil
{
	internal static readonly Dictionary<String, StylePropertyId> s_NameToId; //Field offset: 0x0
	internal static readonly Dictionary<StylePropertyId, String> s_IdToName; //Field offset: 0x8
	internal static readonly Dictionary<String, String> s_UssNameToCSharpName; //Field offset: 0x10
	internal static readonly Dictionary<String, String> s_CSharpNameToUssName; //Field offset: 0x18
	internal static readonly HashSet<StylePropertyId> s_AnimatableProperties; //Field offset: 0x20
	internal static readonly Dictionary<StylePropertyId, UsageHints> s_AnimatableWithUsageHintProperties; //Field offset: 0x28

	internal static Dictionary<String, StylePropertyId> propertyNameToStylePropertyId
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 78
	}

	internal static Dictionary<StylePropertyId, String> stylePropertyIdToPropertyName
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 79
	}

	private static StylePropertyUtil() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static Dictionary<String, StylePropertyId> get_propertyNameToStylePropertyId() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static Dictionary<StylePropertyId, String> get_stylePropertyIdToPropertyName() { }

	public static bool IsAnimatable(StylePropertyId id) { }

	public static bool IsMatchingShorthand(StylePropertyId shorthand, StylePropertyId id) { }

	public static bool TryGetEnumIntValue(StyleEnumType enumType, string value, out int intValue) { }

}

