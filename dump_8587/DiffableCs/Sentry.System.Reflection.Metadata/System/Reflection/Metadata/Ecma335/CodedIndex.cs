namespace System.Reflection.Metadata.Ecma335;

internal static class CodedIndex
{
	private enum CustomAttributeTypeTag : int
	{
		MethodDef = 2,
		MemberRef = 3,
		BitCount = 3,
	}

	private enum HasConstantTag : int
	{
		Field = 0,
		Param = 1,
		Property = 2,
		BitCount = 2,
	}

	private enum HasCustomAttributeTag : int
	{
		MethodDef = 0,
		Field = 1,
		TypeRef = 2,
		TypeDef = 3,
		Param = 4,
		InterfaceImpl = 5,
		MemberRef = 6,
		Module = 7,
		DeclSecurity = 8,
		Property = 9,
		Event = 10,
		StandAloneSig = 11,
		ModuleRef = 12,
		TypeSpec = 13,
		Assembly = 14,
		AssemblyRef = 15,
		File = 16,
		ExportedType = 17,
		ManifestResource = 18,
		GenericParam = 19,
		GenericParamConstraint = 20,
		MethodSpec = 21,
		BitCount = 5,
	}

	private enum HasCustomDebugInformationTag : int
	{
		MethodDef = 0,
		Field = 1,
		TypeRef = 2,
		TypeDef = 3,
		Param = 4,
		InterfaceImpl = 5,
		MemberRef = 6,
		Module = 7,
		DeclSecurity = 8,
		Property = 9,
		Event = 10,
		StandAloneSig = 11,
		ModuleRef = 12,
		TypeSpec = 13,
		Assembly = 14,
		AssemblyRef = 15,
		File = 16,
		ExportedType = 17,
		ManifestResource = 18,
		GenericParam = 19,
		GenericParamConstraint = 20,
		MethodSpec = 21,
		Document = 22,
		LocalScope = 23,
		LocalVariable = 24,
		LocalConstant = 25,
		ImportScope = 26,
		BitCount = 5,
	}

	private enum HasDeclSecurityTag : int
	{
		TypeDef = 0,
		MethodDef = 1,
		Assembly = 2,
		BitCount = 2,
	}

	private enum HasFieldMarshalTag : int
	{
		Field = 0,
		Param = 1,
		BitCount = 1,
	}

	private enum HasSemanticsTag : int
	{
		Event = 0,
		Property = 1,
		BitCount = 1,
	}

	private enum ImplementationTag : int
	{
		File = 0,
		AssemblyRef = 1,
		ExportedType = 2,
		BitCount = 2,
	}

	private enum MemberForwardedTag : int
	{
		Field = 0,
		MethodDef = 1,
		BitCount = 1,
	}

	private enum MemberRefParentTag : int
	{
		TypeDef = 0,
		TypeRef = 1,
		ModuleRef = 2,
		MethodDef = 3,
		TypeSpec = 4,
		BitCount = 3,
	}

	private enum MethodDefOrRefTag : int
	{
		MethodDef = 0,
		MemberRef = 1,
		BitCount = 1,
	}

	private enum ResolutionScopeTag : int
	{
		Module = 0,
		ModuleRef = 1,
		AssemblyRef = 2,
		TypeRef = 3,
		BitCount = 2,
	}

	private enum TypeDefOrRefOrSpecTag : int
	{
		TypeDef = 0,
		TypeRef = 1,
		TypeSpec = 2,
		BitCount = 2,
	}

	private enum TypeDefOrRefTag : int
	{
		TypeDef = 0,
		TypeRef = 1,
		BitCount = 2,
	}

	private enum TypeOrMethodDefTag : int
	{
		TypeDef = 0,
		MethodDef = 1,
		BitCount = 1,
	}


	public static int CustomAttributeType(EntityHandle handle) { }

	public static int HasConstant(EntityHandle handle) { }

	public static int HasCustomAttribute(EntityHandle handle) { }

	public static int HasCustomDebugInformation(EntityHandle handle) { }

	public static int HasDeclSecurity(EntityHandle handle) { }

	public static int HasFieldMarshal(EntityHandle handle) { }

	public static int HasSemantics(EntityHandle handle) { }

	public static int Implementation(EntityHandle handle) { }

	public static int MemberForwarded(EntityHandle handle) { }

	public static int MemberRefParent(EntityHandle handle) { }

	public static int MethodDefOrRef(EntityHandle handle) { }

	public static int ResolutionScope(EntityHandle handle) { }

	private static CustomAttributeTypeTag ToCustomAttributeTypeTag(HandleKind kind) { }

	private static HasConstantTag ToHasConstantTag(HandleKind kind) { }

	private static HasCustomAttributeTag ToHasCustomAttributeTag(HandleKind kind) { }

	private static HasCustomDebugInformationTag ToHasCustomDebugInformationTag(HandleKind kind) { }

	private static HasDeclSecurityTag ToHasDeclSecurityTag(HandleKind kind) { }

	private static HasFieldMarshalTag ToHasFieldMarshalTag(HandleKind kind) { }

	private static HasSemanticsTag ToHasSemanticsTag(HandleKind kind) { }

	private static ImplementationTag ToImplementationTag(HandleKind kind) { }

	private static MemberForwardedTag ToMemberForwardedTag(HandleKind kind) { }

	private static MemberRefParentTag ToMemberRefParentTag(HandleKind kind) { }

	private static MethodDefOrRefTag ToMethodDefOrRefTag(HandleKind kind) { }

	private static ResolutionScopeTag ToResolutionScopeTag(HandleKind kind) { }

	private static TypeDefOrRefOrSpecTag ToTypeDefOrRefOrSpecTag(HandleKind kind) { }

	private static TypeDefOrRefTag ToTypeDefOrRefTag(HandleKind kind) { }

	private static TypeOrMethodDefTag ToTypeOrMethodDefTag(HandleKind kind) { }

	public static int TypeDefOrRef(EntityHandle handle) { }

	public static int TypeDefOrRefOrSpec(EntityHandle handle) { }

	public static int TypeOrMethodDef(EntityHandle handle) { }

}

