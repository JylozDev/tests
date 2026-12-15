namespace System.Reflection.Metadata.Ecma335;

internal static class TokenTypeIds
{
	internal const uint Module = 0; //Field offset: 0x0
	internal const uint ExportedType = 654311424; //Field offset: 0x0
	internal const uint ManifestResource = 671088640; //Field offset: 0x0
	internal const uint NestedClass = 687865856; //Field offset: 0x0
	internal const uint GenericParam = 704643072; //Field offset: 0x0
	internal const uint MethodSpec = 721420288; //Field offset: 0x0
	internal const uint GenericParamConstraint = 738197504; //Field offset: 0x0
	internal const uint Document = 805306368; //Field offset: 0x0
	internal const uint MethodDebugInformation = 822083584; //Field offset: 0x0
	internal const uint LocalScope = 838860800; //Field offset: 0x0
	internal const uint LocalVariable = 855638016; //Field offset: 0x0
	internal const uint LocalConstant = 872415232; //Field offset: 0x0
	internal const uint ImportScope = 889192448; //Field offset: 0x0
	internal const uint AsyncMethod = 905969664; //Field offset: 0x0
	internal const uint CustomDebugInformation = 922746880; //Field offset: 0x0
	internal const uint UserString = 1879048192; //Field offset: 0x0
	internal const int RowIdBitCount = 24; //Field offset: 0x0
	internal const uint RIDMask = 16777215; //Field offset: 0x0
	internal const uint File = 637534208; //Field offset: 0x0
	internal const uint AssemblyRef = 587202560; //Field offset: 0x0
	internal const uint Assembly = 536870912; //Field offset: 0x0
	internal const uint TypeSpec = 452984832; //Field offset: 0x0
	internal const uint TypeRef = 16777216; //Field offset: 0x0
	internal const uint TypeDef = 33554432; //Field offset: 0x0
	internal const uint FieldDef = 67108864; //Field offset: 0x0
	internal const uint MethodDef = 100663296; //Field offset: 0x0
	internal const uint ParamDef = 134217728; //Field offset: 0x0
	internal const uint InterfaceImpl = 150994944; //Field offset: 0x0
	internal const uint MemberRef = 167772160; //Field offset: 0x0
	internal const uint Constant = 184549376; //Field offset: 0x0
	internal const uint TypeMask = 2130706432; //Field offset: 0x0
	internal const uint CustomAttribute = 201326592; //Field offset: 0x0
	internal const uint Signature = 285212672; //Field offset: 0x0
	internal const uint EventMap = 301989888; //Field offset: 0x0
	internal const uint Event = 335544320; //Field offset: 0x0
	internal const uint PropertyMap = 352321536; //Field offset: 0x0
	internal const uint Property = 385875968; //Field offset: 0x0
	internal const uint MethodSemantics = 402653184; //Field offset: 0x0
	internal const uint MethodImpl = 419430400; //Field offset: 0x0
	internal const uint ModuleRef = 436207616; //Field offset: 0x0
	internal const uint DeclSecurity = 234881024; //Field offset: 0x0
	internal const uint VirtualBit = 2147483648; //Field offset: 0x0

	internal static bool IsEntityOrUserStringToken(uint vToken) { }

	internal static bool IsEntityToken(uint vToken) { }

	internal static bool IsValidRowId(uint rowId) { }

	internal static bool IsValidRowId(int rowId) { }

}

