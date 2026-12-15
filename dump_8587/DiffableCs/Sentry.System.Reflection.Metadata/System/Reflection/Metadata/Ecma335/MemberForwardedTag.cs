namespace System.Reflection.Metadata.Ecma335;

internal static class MemberForwardedTag
{
	internal const int NumberOfBits = 1; //Field offset: 0x0
	internal const int LargeRowSize = 32768; //Field offset: 0x0
	internal const uint Field = 0; //Field offset: 0x0
	internal const uint MethodDef = 1; //Field offset: 0x0
	internal const uint TagMask = 1; //Field offset: 0x0
	internal const TableMask TablesReferenced = 80; //Field offset: 0x0
	internal const uint TagToTokenTypeByteVector = 1540; //Field offset: 0x0

	internal static uint ConvertMethodDefToTag(MethodDefinitionHandle methodDef) { }

	internal static EntityHandle ConvertToHandle(uint memberForwarded) { }

}

