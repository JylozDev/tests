namespace Game.Battle.Inventory;

[IsReadOnly]
public struct TakeItemAction : IItemAction
{
	[CompilerGenerated]
	private readonly List<Int32> <EntityIds>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly List<InventoryTakeCommand> <Commands>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly IReadOnlyList<ExternalItemMoveContext> <FromContexts>k__BackingField; //Field offset: 0x10

	public List<InventoryTakeCommand> Commands
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public List<Int32> EntityIds
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IReadOnlyList<ExternalItemMoveContext> FromContexts
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TakeItemAction(List<Int32> entityIds, List<InventoryTakeCommand> commands, IReadOnlyList<ExternalItemMoveContext> fromContexts) { }

	[CompilerGenerated]
	public List<InventoryTakeCommand> get_Commands() { }

	[CompilerGenerated]
	public List<Int32> get_EntityIds() { }

	[CompilerGenerated]
	public IReadOnlyList<ExternalItemMoveContext> get_FromContexts() { }

}

