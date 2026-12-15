namespace System.Reflection.Metadata.Ecma335;

internal static class CustomAttributeTypeTag
{
	internal const int NumberOfBits = 3; //Field offset: 0x0
	internal const int LargeRowSize = 8192; //Field offset: 0x0
	internal const uint MethodDef = 2; //Field offset: 0x0
	internal const uint MemberRef = 3; //Field offset: 0x0
	internal const uint TagMask = 7; //Field offset: 0x0
	internal const ulong TagToTokenTypeByteVector = 168165376; //Field offset: 0x0
	internal const TableMask TablesReferenced = 1088; //Field offset: 0x0

	internal static EntityHandle ConvertToHandle(uint customAttributeType) { }

}

