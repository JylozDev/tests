namespace Game.Battle.EntityModel.PointOfInterest;

public class PointOfInterestViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<PointOfInterestDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private Event <DamageHit>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Event <GiveItem>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Event <OverrideUseStart>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <OverrideInterrupted>k__BackingField; //Field offset: 0x30

	public private Event DamageHit
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event GiveItem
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

	public private IdentifiedProperty<PointOfInterestDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event OverrideInterrupted
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event OverrideUseStart
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PointOfInterestViewDescription() { }

	[CompilerGenerated]
	public Event get_DamageHit() { }

	[CompilerGenerated]
	public Event get_GiveItem() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<PointOfInterestDescription> get_Identified() { }

	[CompilerGenerated]
	public Event get_OverrideInterrupted() { }

	[CompilerGenerated]
	public Event get_OverrideUseStart() { }

	[CompilerGenerated]
	private void set_DamageHit(Event value) { }

	[CompilerGenerated]
	private void set_GiveItem(Event value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<PointOfInterestDescription> value) { }

	[CompilerGenerated]
	private void set_OverrideInterrupted(Event value) { }

	[CompilerGenerated]
	private void set_OverrideUseStart(Event value) { }

}

