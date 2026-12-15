namespace Game.Battle.Entities.Building;

public class CumulativeChargerViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CumulativeChargerDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <ActionTip>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Optional")]
	private Event <ChargingEvent>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Optional")]
	private Event <ChargeFinishEvent>k__BackingField; //Field offset: 0x30

	public private LocalizedString ActionTip
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event ChargeFinishEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event ChargingEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<CumulativeChargerDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CumulativeChargerViewDescription() { }

	[CompilerGenerated]
	public LocalizedString get_ActionTip() { }

	[CompilerGenerated]
	public Event get_ChargeFinishEvent() { }

	[CompilerGenerated]
	public Event get_ChargingEvent() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CumulativeChargerDescription> get_Identified() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	private void set_ActionTip(LocalizedString value) { }

	[CompilerGenerated]
	private void set_ChargeFinishEvent(Event value) { }

	[CompilerGenerated]
	private void set_ChargingEvent(Event value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CumulativeChargerDescription> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

}

