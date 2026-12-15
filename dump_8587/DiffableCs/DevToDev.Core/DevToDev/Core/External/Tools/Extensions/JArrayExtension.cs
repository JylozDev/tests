namespace DevToDev.Core.External.Tools.Extensions;

[Extension]
internal static class JArrayExtension
{

	[Extension]
	public static void AddAnyBoxedType(JArray jsonArray, object value) { }

	[Extension]
	public static IEnumerable<Object> GetAnyBoxedTypeOfValues(JArray jsonArray) { }

}

