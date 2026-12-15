namespace Game.Battle.Inventory;

public class ItemSplitModel
{
	internal enum SplitIntention : int
	{
		Close = 0,
		Open = 1,
		Auto = 2,
	}

	[CompilerGenerated]
	private SplitIntention <Intention>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Count>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private IItemMoveContext <ToContext>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IItemMoveContext <FromContext>k__BackingField; //Field offset: 0x20

	public int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private IItemMoveContext FromContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SplitIntention Intention
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private IItemMoveContext ToContext
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ItemSplitModel() { }

	[CompilerGenerated]
	public int get_Count() { }

	[CompilerGenerated]
	public IItemMoveContext get_FromContext() { }

	[CompilerGenerated]
	public SplitIntention get_Intention() { }

	[CompilerGenerated]
	public IItemMoveContext get_ToContext() { }

	[CompilerGenerated]
	public void set_Count(int value) { }

	[CompilerGenerated]
	private void set_FromContext(IItemMoveContext value) { }

	[CompilerGenerated]
	private void set_Intention(SplitIntention value) { }

	[CompilerGenerated]
	private void set_ToContext(IItemMoveContext value) { }

	public void SetAuto(IItemMoveContext from, IItemMoveContext to) { }

	public void SetClose() { }

	public void SetOpen(IItemMoveContext from, IItemMoveContext to) { }

}

