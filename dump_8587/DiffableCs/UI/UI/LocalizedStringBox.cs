namespace UI;

internal class LocalizedStringBox : ILocalizationArgument<LocalizedString>
{
	private LocalizedString _value; //Field offset: 0x10
	private TableReference _table; //Field offset: 0x18
	private TableEntryReference _tableEntry; //Field offset: 0x38

	public LocalizedStringBox() { }

	public override bool SetValue(LocalizedString value) { }

	public virtual string ToString() { }

}

