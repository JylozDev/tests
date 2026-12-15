namespace System.Reflection;

[Extension]
internal static class NetstandardHelpers
{

	[Extension]
	[UnconditionalSuppressMessage("ReflectionAnalysis", "IL2070:UnrecognizedReflectionPattern", Justification = "This is finding the MemberInfo with the same MetadataToken as specified MemberInfo. If the specified MemberInfo exists and wasn't trimmed, then the current Type's MemberInfo couldn't have been trimmed.")]
	public static MemberInfo GetMemberWithSameMetadataDefinitionAs(Type type, MemberInfo member) { }

	[Extension]
	public static ReadOnlySpan<ParameterInfo> GetParametersAsSpan(MethodBase metaMethod) { }

	[Extension]
	private static bool HasSameMetadataDefinitionAs(MemberInfo info, MemberInfo other) { }

	[Extension]
	public static bool IsGenericMethodParameter(Type type) { }

}

