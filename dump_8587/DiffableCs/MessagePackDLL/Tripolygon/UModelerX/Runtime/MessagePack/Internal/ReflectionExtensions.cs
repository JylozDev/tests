namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

[Extension]
internal static class ReflectionExtensions
{

	[Extension]
	public static bool IsAnonymous(TypeInfo type) { }

	[Extension]
	public static bool IsIndexer(PropertyInfo propertyInfo) { }

	[Extension]
	public static bool IsNullable(TypeInfo type) { }

	[Extension]
	public static bool IsPublic(TypeInfo type) { }

}

