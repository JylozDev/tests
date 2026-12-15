namespace System.Reflection.Metadata.Ecma335;

internal static class HasSemanticsTag
{
	internal const int NumberOfBits = 1; //Field offset: 0x0
	internal const int LargeRowSize = 32768; //Field offset: 0x0
	internal const uint Event = 0; //Field offset: 0x0
	internal const uint Property = 1; //Field offset: 0x0
	internal const uint TagMask = 1; //Field offset: 0x0
	internal const TableMask TablesReferenced = 9437184; //Field offset: 0x0
	internal const uint TagToTokenTypeByteVector = 5908; //Field offset: 0x0

	internal static uint ConvertEventHandleToTag(EventDefinitionHandle eventDef) { }

	internal static uint ConvertPropertyHandleToTag(PropertyDefinitionHandle propertyDef) { }

	internal static EntityHandle ConvertToHandle(uint hasSemantic) { }

}

