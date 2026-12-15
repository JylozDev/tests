namespace System.Reflection.Metadata.Ecma335;

internal static class MethodDefOrRefTag
{
	internal const int NumberOfBits = 1; //Field offset: 0x0
	internal const int LargeRowSize = 32768; //Field offset: 0x0
	internal const uint MethodDef = 0; //Field offset: 0x0
	internal const uint MemberRef = 1; //Field offset: 0x0
	internal const uint TagMask = 1; //Field offset: 0x0
	internal const TableMask TablesReferenced = 1088; //Field offset: 0x0
	internal const uint TagToTokenTypeByteVector = 2566; //Field offset: 0x0

	internal static EntityHandle ConvertToHandle(uint methodDefOrRef) { }

}

