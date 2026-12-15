namespace Game.Battle.Inventory.Progress;

public class InventoryProgressItemModel
{
	[CompilerGenerated]
	private float <Progress>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private long <ReloadEndTs>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IItemMoveContext <SourceItemContext>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private IItemMoveContext <TargetItemContext>k__BackingField; //Field offset: 0x28

	public bool IsUsing
	{
		 get { } //Length: 9
	}

	public private float Progress
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public long ReloadEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public IItemMoveContext SourceItemContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IItemMoveContext TargetItemContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public InventoryProgressItemModel() { }

	public void Clear() { }

	public bool get_IsUsing() { }

	[CompilerGenerated]
	public float get_Progress() { }

	[CompilerGenerated]
	public long get_ReloadEndTs() { }

	[CompilerGenerated]
	public IItemMoveContext get_SourceItemContext() { }

	[CompilerGenerated]
	public IItemMoveContext get_TargetItemContext() { }

	public bool IsEqualsSource(IItemMoveContext context) { }

	[CompilerGenerated]
	private void set_Progress(float value) { }

	[CompilerGenerated]
	public void set_ReloadEndTs(long value) { }

	[CompilerGenerated]
	public void set_SourceItemContext(IItemMoveContext value) { }

	[CompilerGenerated]
	public void set_TargetItemContext(IItemMoveContext value) { }

	public void SetProgress(float progress) { }

	public void SetSource(IItemMoveContext itemMoveContext) { }

	public void SetTarget(IItemMoveContext target) { }

}

