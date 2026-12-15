namespace Game.Battle.Inventory.Pages;

public abstract class InventoryPaginatorModel : IPaginatorModel
{
	[CompilerGenerated]
	private int <PageIndex>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <TotalPages>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly List<Int32> <FilledPages>k__BackingField; //Field offset: 0x18

	public List<Int32> FilledPages
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public abstract bool IsEmpty
	{
		 get { } //Length: 0
	}

	public private override int PageIndex
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public override int TotalPages
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	protected InventoryPaginatorModel(int pagesCount) { }

	[CompilerGenerated]
	public List<Int32> get_FilledPages() { }

	public abstract bool get_IsEmpty() { }

	[CompilerGenerated]
	public override int get_PageIndex() { }

	[CompilerGenerated]
	public override int get_TotalPages() { }

	public override void GoTo(int pageIndex) { }

	public bool HasItemsOnPage(int pageIndex) { }

	public override void Next() { }

	public override void Previous() { }

	[CompilerGenerated]
	private void set_PageIndex(int value) { }

}

