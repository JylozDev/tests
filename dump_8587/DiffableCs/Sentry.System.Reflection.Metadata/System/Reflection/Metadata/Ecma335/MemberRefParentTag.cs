namespace System.Reflection.Metadata.Ecma335;

internal static class MemberRefParentTag
{
	internal const int NumberOfBits = 3; //Field offset: 0x0
	internal const int LargeRowSize = 8192; //Field offset: 0x0
	internal const uint TypeDef = 0; //Field offset: 0x0
	internal const uint TypeRef = 1; //Field offset: 0x0
	internal const uint ModuleRef = 2; //Field offset: 0x0
	internal const uint MethodDef = 3; //Field offset: 0x0
	internal const uint TypeSpec = 4; //Field offset: 0x0
	internal const uint TagMask = 7; //Field offset: 0x0
	internal const TableMask TablesReferenced = 201326662; //Field offset: 0x0
	internal const ulong TagToTokenTypeByteVector = 116066484482; //Field offset: 0x0

	internal static EntityHandle ConvertToHandle(uint memberRef) { }

}

