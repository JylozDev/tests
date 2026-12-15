namespace Game.Global.Prison;

[CreateAssetMenu(fileName = "PrisonSoundViewDescription", menuName = "ScriptableObjects/PrisonSoundViewDescription")]
public class PrisonSoundViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[Header("Accusation dialog")]
	[SerializeField]
	private Event <RunOrAwayEvent>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Event <AccusationEvent>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Event <DeviationEvent>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <BlackScreenAndImprisonmentEvent>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Event <BlackScreenToPrisonEvent>k__BackingField; //Field offset: 0x38

	public private Event AccusationEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event BlackScreenAndImprisonmentEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event BlackScreenToPrisonEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event DeviationEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event RunOrAwayEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PrisonSoundViewDescription() { }

	[CompilerGenerated]
	public Event get_AccusationEvent() { }

	[CompilerGenerated]
	public Event get_BlackScreenAndImprisonmentEvent() { }

	[CompilerGenerated]
	public Event get_BlackScreenToPrisonEvent() { }

	[CompilerGenerated]
	public Event get_DeviationEvent() { }

	[CompilerGenerated]
	public Event get_RunOrAwayEvent() { }

	[CompilerGenerated]
	private void set_AccusationEvent(Event value) { }

	[CompilerGenerated]
	private void set_BlackScreenAndImprisonmentEvent(Event value) { }

	[CompilerGenerated]
	private void set_BlackScreenToPrisonEvent(Event value) { }

	[CompilerGenerated]
	private void set_DeviationEvent(Event value) { }

	[CompilerGenerated]
	private void set_RunOrAwayEvent(Event value) { }

}

