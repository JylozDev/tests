namespace System.Reflection;

internal sealed class NullabilityInfoContext
{
	[Flags]
	private enum NotAnnotatedStatus : int
	{
		None = 0,
		Private = 1,
		Internal = 2,
	}

	[IsReadOnly]
	private struct NullableAttributeStateParser
	{
		private static readonly object UnknownByte; //Field offset: 0x0
		private readonly object _nullableAttributeArgument; //Field offset: 0x0

		public static NullableAttributeStateParser Unknown
		{
			 get { } //Length: 98
		}

		private static NullableAttributeStateParser() { }

		public NullableAttributeStateParser(object nullableAttributeArgument) { }

		public static NullableAttributeStateParser get_Unknown() { }

		public bool ParseNullableState(int index, ref NullabilityState state) { }

	}

	private readonly Dictionary<Module, NotAnnotatedStatus> _publicOnlyModules; //Field offset: 0x10
	private readonly Dictionary<MemberInfo, NullabilityState> _context; //Field offset: 0x18

	public NullabilityInfoContext() { }

	[CompilerGenerated]
	internal static int <TryUpdateGenericTypeParameterNullabilityFromReflectedType>g__CountNullabilityStates|25_0(Type type) { }

	private void CheckGenericParameters(NullabilityInfo nullability, MemberInfo metaMember, Type metaType, Type reflectedType) { }

	private static void CheckNullabilityAttributes(NullabilityInfo nullability, IList<CustomAttributeData> attributes) { }

	private void CheckParameterMetadataType(ParameterInfo parameter, NullabilityInfo nullability) { }

	public NullabilityInfo Create(ParameterInfo parameterInfo) { }

	public NullabilityInfo Create(PropertyInfo propertyInfo) { }

	public NullabilityInfo Create(FieldInfo fieldInfo) { }

	private static NullableAttributeStateParser CreateParser(IList<CustomAttributeData> customAttributes) { }

	private static MemberInfo GetMemberMetadataDefinition(MemberInfo member) { }

	private static ParameterInfo GetMetaParameter(MethodBase metaMethod, ParameterInfo parameter) { }

	private static MethodInfo GetMethodMetadataDefinition(MethodInfo method) { }

	private NullabilityInfo GetNullabilityInfo(MemberInfo memberInfo, Type type, NullableAttributeStateParser parser, ref int index) { }

	private NullabilityInfo GetNullabilityInfo(MemberInfo memberInfo, Type type, NullableAttributeStateParser parser) { }

	private Nullable<NullabilityState> GetNullableContext(MemberInfo memberInfo) { }

	private static Type GetPropertyMetaType(PropertyInfo property) { }

	private bool IsPrivateOrInternalFieldAndAnnotationDisabled(FieldInfo fieldInfo) { }

	private bool IsPrivateOrInternalMethodAndAnnotationDisabled(MethodBase method) { }

	private bool IsPublicOnly(bool isPrivate, bool isFamilyAndAssembly, bool isAssembly, Module module) { }

	private static bool IsValueTypeOrValueTypeByRef(Type type) { }

	private static NotAnnotatedStatus PopulateAnnotationInfo(IList<CustomAttributeData> customAttributes) { }

	private static NullabilityState TranslateByte(object value) { }

	private static NullabilityState TranslateByte(byte b) { }

	private void TryLoadGenericMetaTypeNullability(MemberInfo memberInfo, NullabilityInfo nullability) { }

	private static bool TryPopulateNullabilityInfo(NullabilityInfo nullability, NullableAttributeStateParser parser, ref int index) { }

	private bool TryUpdateGenericParameterNullability(NullabilityInfo nullability, Type genericParameter, Type reflectedType) { }

	private bool TryUpdateGenericTypeParameterNullabilityFromReflectedType(NullabilityInfo nullability, Type genericParameter, Type context, Type reflectedType) { }

}

