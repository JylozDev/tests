namespace System.Reflection.Metadata.Ecma335;

internal static class HasDeclSecurityTag
{
	internal const int NumberOfBits = 2; //Field offset: 0x0
	internal const int LargeRowSize = 16384; //Field offset: 0x0
	internal const uint TypeDef = 0; //Field offset: 0x0
	internal const uint MethodDef = 1; //Field offset: 0x0
	internal const uint Assembly = 2; //Field offset: 0x0
	internal const uint TagMask = 3; //Field offset: 0x0
	internal const TableMask TablesReferenced = 4294967364; //Field offset: 0x0
	internal const uint TagToTokenTypeByteVector = 2098690; //Field offset: 0x0

	internal static EntityHandle ConvertToHandle(uint hasDeclSecurity) { }

	internal static uint ConvertToTag(EntityHandle handle) { }

}

