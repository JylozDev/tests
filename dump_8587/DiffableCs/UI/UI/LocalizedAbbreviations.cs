namespace UI;

internal class LocalizedAbbreviations : ITimeAbbreviations
{
	[SerializeField]
	private LocalizedString _days; //Field offset: 0x10
	[SerializeField]
	private LocalizedString _hours; //Field offset: 0x18
	[SerializeField]
	private LocalizedString _minutes; //Field offset: 0x20
	[SerializeField]
	private LocalizedString _extraMinutes; //Field offset: 0x28
	[SerializeField]
	private LocalizedString _seconds; //Field offset: 0x30

	public LocalizedAbbreviations() { }

	public override string GetDays() { }

	public override string GetExtraMinutes() { }

	public override string GetHours() { }

	public override string GetMinutes() { }

	public override string GetSeconds() { }

}

