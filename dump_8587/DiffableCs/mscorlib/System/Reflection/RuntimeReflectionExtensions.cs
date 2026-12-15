namespace System.Reflection;

[Extension]
public static class RuntimeReflectionExtensions
{

	[Extension]
	public static FieldInfo GetRuntimeField(Type type, string name) { }

	[Extension]
	public static IEnumerable<FieldInfo> GetRuntimeFields(Type type) { }

	[Extension]
	public static MethodInfo GetRuntimeMethod(Type type, string name, Type[] parameters) { }

	[Extension]
	public static IEnumerable<MethodInfo> GetRuntimeMethods(Type type) { }

	[Extension]
	public static IEnumerable<PropertyInfo> GetRuntimeProperties(Type type) { }

	[Extension]
	public static PropertyInfo GetRuntimeProperty(Type type, string name) { }

}

