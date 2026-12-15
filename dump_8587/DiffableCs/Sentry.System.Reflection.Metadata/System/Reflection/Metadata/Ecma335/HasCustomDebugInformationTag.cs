namespace System.Reflection.Metadata.Ecma335;

internal static class HasCustomDebugInformationTag
{
	internal const int NumberOfBits = 5; //Field offset: 0x0
	internal const uint InvalidTokenType = 4294967295; //Field offset: 0x0
	internal const uint TagMask = 31; //Field offset: 0x0
	internal const uint Import = 26; //Field offset: 0x0
	internal const uint LocalConstant = 25; //Field offset: 0x0
	internal const uint LocalVariable = 24; //Field offset: 0x0
	internal const uint LocalScope = 23; //Field offset: 0x0
	internal const uint Document = 22; //Field offset: 0x0
	internal const uint MethodSpec = 21; //Field offset: 0x0
	internal const uint GenericParamConstraint = 20; //Field offset: 0x0
	internal const uint GenericParam = 19; //Field offset: 0x0
	internal const uint ManifestResource = 18; //Field offset: 0x0
	internal const uint ExportedType = 17; //Field offset: 0x0
	internal const uint File = 16; //Field offset: 0x0
	internal const uint AssemblyRef = 15; //Field offset: 0x0
	[Nullable(1)]
	internal static UInt32[] TagToTokenTypeArray; //Field offset: 0x0
	internal const uint Assembly = 14; //Field offset: 0x0
	internal const uint ModuleRef = 12; //Field offset: 0x0
	internal const uint StandAloneSig = 11; //Field offset: 0x0
	internal const uint Event = 10; //Field offset: 0x0
	internal const uint Property = 9; //Field offset: 0x0
	internal const uint DeclSecurity = 8; //Field offset: 0x0
	internal const uint Module = 7; //Field offset: 0x0
	internal const uint MemberRef = 6; //Field offset: 0x0
	internal const uint InterfaceImpl = 5; //Field offset: 0x0
	internal const uint Param = 4; //Field offset: 0x0
	internal const uint TypeDef = 3; //Field offset: 0x0
	internal const uint TypeRef = 2; //Field offset: 0x0
	internal const uint Field = 1; //Field offset: 0x0
	internal const uint MethodDef = 0; //Field offset: 0x0
	internal const int LargeRowSize = 2048; //Field offset: 0x0
	internal const uint TypeSpec = 13; //Field offset: 0x0
	internal const TableMask TablesReferenced = 17202722915895127; //Field offset: 0x0

	private static HasCustomDebugInformationTag() { }

	internal static EntityHandle ConvertToHandle(uint taggedReference) { }

	internal static uint ConvertToTag(EntityHandle handle) { }

}

