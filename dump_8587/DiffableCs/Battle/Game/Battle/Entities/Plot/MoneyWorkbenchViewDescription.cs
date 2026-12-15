namespace Game.Battle.Entities.Plot;

[CreateAssetMenu(fileName = "MoneyWorkbenchViewDescription", menuName = "ScriptableObjects/ViewDescription/MoneyWorkbenchViewDescription")]
public class MoneyWorkbenchViewDescription : ScriptableObject
{
	[CompilerGenerated]
	[SerializeField]
	private Event <LaunderingSound>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Event <FinishLaunderingSound>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Sprite <FastLaunderingSprite>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private GroupsOrderList <GroupsOrder>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private BuilderSlotViewDescription <SpeedupSlot>k__BackingField; //Field offset: 0x40

	public private Sprite FastLaunderingSprite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event FinishLaunderingSound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GroupsOrderList GroupsOrder
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event LaunderingSound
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

	public private BuilderSlotViewDescription SpeedupSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MoneyWorkbenchViewDescription() { }

	[CompilerGenerated]
	public Sprite get_FastLaunderingSprite() { }

	[CompilerGenerated]
	public Event get_FinishLaunderingSound() { }

	[CompilerGenerated]
	public GroupsOrderList get_GroupsOrder() { }

	[CompilerGenerated]
	public Event get_LaunderingSound() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public BuilderSlotViewDescription get_SpeedupSlot() { }

	private void OnValidate() { }

	[CompilerGenerated]
	private void set_FastLaunderingSprite(Sprite value) { }

	[CompilerGenerated]
	private void set_FinishLaunderingSound(Event value) { }

	[CompilerGenerated]
	private void set_GroupsOrder(GroupsOrderList value) { }

	[CompilerGenerated]
	private void set_LaunderingSound(Event value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_SpeedupSlot(BuilderSlotViewDescription value) { }

}

