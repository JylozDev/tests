namespace UnityEngine.Localization.Tables;

public class StringTableEntry : TableEntry
{
	private FormatCache m_FormatCache; //Field offset: 0x28

	public FormatCache FormatCache
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public bool IsSmart
	{
		 get { } //Length: 123
		 set { } //Length: 184
	}

	public string Value
	{
		 get { } //Length: 27
		 set { } //Length: 146
	}

	internal StringTableEntry() { }

	public FormatCache get_FormatCache() { }

	public bool get_IsSmart() { }

	public string get_Value() { }

	public string GetLocalizedString() { }

	public string GetLocalizedString(Object[] args) { }

	public string GetLocalizedString(IList<Object> args) { }

	public string GetLocalizedString(IFormatProvider formatProvider, IList<Object> args) { }

	public string GetLocalizedString(IFormatProvider formatProvider, IList<Object> args, PseudoLocale pseudoLocale) { }

	internal FormatCache GetOrCreateFormatCache() { }

	public void RemoveFromTable() { }

	public void set_FormatCache(FormatCache value) { }

	public void set_IsSmart(bool value) { }

	public void set_Value(string value) { }

}

