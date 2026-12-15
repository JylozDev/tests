namespace Game.Battle.EntityModel.PointOfInterest;

public class PointOfInterestViewDescriptions : ViewDescriptions<PointOfInterestDescription, PointOfInterestViewDescription>
{
	[CompilerGenerated]
	[Header("Звуки по умолчанию")]
	[SerializeField]
	private Event <DamageHit>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <GiveItem>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Event <UseStart>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Event <Interrupted>k__BackingField; //Field offset: 0x40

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

	public private Event Interrupted
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event UseStart
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PointOfInterestViewDescriptions() { }

	[CompilerGenerated]
	public Event get_DamageHit() { }

	[CompilerGenerated]
	public Event get_GiveItem() { }

	[CompilerGenerated]
	public Event get_Interrupted() { }

	[CompilerGenerated]
	public Event get_UseStart() { }

	[CompilerGenerated]
	private void set_DamageHit(Event value) { }

	[CompilerGenerated]
	private void set_GiveItem(Event value) { }

	[CompilerGenerated]
	private void set_Interrupted(Event value) { }

	[CompilerGenerated]
	private void set_UseStart(Event value) { }

}

