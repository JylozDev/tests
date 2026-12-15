namespace Game.Battle.Entities.Plot.DefenseBlock;

public class DefenseBlockViewDescriptions : ScriptableObject
{
	[CompilerGenerated]
	[Header("Sounds")]
	[SerializeField]
	private Event <SingleBreakEvent>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Event <RaidedEvent>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Event <RaidedLoop>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <RepairedEvent>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private GroupsOrderList <GroupsOrder>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private BuilderSlotViewDescription <SpecialModuleSlot>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private BuilderSlotViewDescription <DefenseModuleSlot>k__BackingField; //Field offset: 0x50

	public private BuilderSlotViewDescription DefenseModuleSlot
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

	public private LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event RaidedEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event RaidedLoop
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event RepairedEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event SingleBreakEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BuilderSlotViewDescription SpecialModuleSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public DefenseBlockViewDescriptions() { }

	[CompilerGenerated]
	public BuilderSlotViewDescription get_DefenseModuleSlot() { }

	[CompilerGenerated]
	public GroupsOrderList get_GroupsOrder() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public Event get_RaidedEvent() { }

	[CompilerGenerated]
	public Event get_RaidedLoop() { }

	[CompilerGenerated]
	public Event get_RepairedEvent() { }

	[CompilerGenerated]
	public Event get_SingleBreakEvent() { }

	[CompilerGenerated]
	public BuilderSlotViewDescription get_SpecialModuleSlot() { }

	private void OnValidate() { }

	[CompilerGenerated]
	private void set_DefenseModuleSlot(BuilderSlotViewDescription value) { }

	[CompilerGenerated]
	private void set_GroupsOrder(GroupsOrderList value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_RaidedEvent(Event value) { }

	[CompilerGenerated]
	private void set_RaidedLoop(Event value) { }

	[CompilerGenerated]
	private void set_RepairedEvent(Event value) { }

	[CompilerGenerated]
	private void set_SingleBreakEvent(Event value) { }

	[CompilerGenerated]
	private void set_SpecialModuleSlot(BuilderSlotViewDescription value) { }

}

