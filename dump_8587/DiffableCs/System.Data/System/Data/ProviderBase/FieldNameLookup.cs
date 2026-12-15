namespace System.Data.ProviderBase;

internal sealed class FieldNameLookup : BasicFieldNameLookup
{
	private readonly int _defaultLocaleID; //Field offset: 0x18

	public FieldNameLookup(IDataReader reader, int defaultLocaleID) { }

}

