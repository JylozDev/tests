namespace System.Reflection.Metadata.Ecma335;

internal static class ResolutionScopeTag
{
	internal const int NumberOfBits = 2; //Field offset: 0x0
	internal const int LargeRowSize = 16384; //Field offset: 0x0
	internal const uint Module = 0; //Field offset: 0x0
	internal const uint ModuleRef = 1; //Field offset: 0x0
	internal const uint AssemblyRef = 2; //Field offset: 0x0
	internal const uint TypeRef = 3; //Field offset: 0x0
	internal const uint TagMask = 3; //Field offset: 0x0
	internal const uint TagToTokenTypeByteVector = 19077632; //Field offset: 0x0
	internal const TableMask TablesReferenced = 34426847235; //Field offset: 0x0

	internal static EntityHandle ConvertToHandle(uint resolutionScope) { }

}

