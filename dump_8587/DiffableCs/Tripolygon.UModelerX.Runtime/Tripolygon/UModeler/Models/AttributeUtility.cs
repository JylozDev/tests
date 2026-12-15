namespace Tripolygon.UModeler.Models;

public static class AttributeUtility
{

	public static bool GetBrowsable(Type type) { }

	public static bool GetBrowsable(MemberInfo memberInfo) { }

	public static string GetDescription(Type type) { }

	public static string GetDescription(MemberInfo memberInfo) { }

	public static string GetDisplayName(Type type, string defaultName) { }

	public static string GetDisplayName(Type type, string defaultName, bool withSpace) { }

	public static string GetDisplayName(MemberInfo memberInfo, string defaultName) { }

	public static string GetDisplayName(MemberInfo memberInfo, string defaultName, bool withSpace) { }

	public static string GetMultilineDisplayName(Type type, string displayName) { }

	public static string GetMultilineDisplayName(MemberInfo memberInfo, string displayName) { }

	public static string ToDisplayName(string name) { }

}

