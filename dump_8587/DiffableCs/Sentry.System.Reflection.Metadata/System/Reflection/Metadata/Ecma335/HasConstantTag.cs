namespace System.Reflection.Metadata.Ecma335;

internal static class HasConstantTag
{
	internal const int NumberOfBits = 2; //Field offset: 0x0
	internal const int LargeRowSize = 16384; //Field offset: 0x0
	internal const uint Field = 0; //Field offset: 0x0
	internal const uint Param = 1; //Field offset: 0x0
	internal const uint Property = 2; //Field offset: 0x0
	internal const uint TagMask = 3; //Field offset: 0x0
	internal const TableMask TablesReferenced = 8388880; //Field offset: 0x0
	internal const uint TagToTokenTypeByteVector = 1509380; //Field offset: 0x0

	internal static EntityHandle ConvertToHandle(uint hasConstant) { }

	internal static uint ConvertToTag(EntityHandle token) { }

}

