namespace System.Reflection;

[Extension]
internal static class TypeAttributesExtensions
{
	private const TypeAttributes Forwarder = 2097152; //Field offset: 0x0
	private const TypeAttributes NestedMask = 6; //Field offset: 0x0

	[Extension]
	public static bool IsForwarder(TypeAttributes flags) { }

	[Extension]
	public static bool IsNested(TypeAttributes flags) { }

}

