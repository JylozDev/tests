namespace Game.Global.LocalizeTimelineEventTrack;

public class LocalizeTimelineEventEntry
{
	[SerializeField]
	private LocaleIdentifier _locale; //Field offset: 0x10
	[SerializeField]
	private Event _event; //Field offset: 0x20

	public Event Event
	{
		 get { } //Length: 5
	}

	public LocaleIdentifier Locale
	{
		 get { } //Length: 11
	}

	public LocalizeTimelineEventEntry() { }

	public Event get_Event() { }

	public LocaleIdentifier get_Locale() { }

}

