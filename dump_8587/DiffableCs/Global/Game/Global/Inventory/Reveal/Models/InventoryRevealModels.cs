namespace Game.Global.Inventory.Reveal.Models;

public class InventoryRevealModels
{
	[CompilerGenerated]
	private static readonly IRevealContainerModel <Dummy>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly InventoryRevealModel <Permanent>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly InventoryRevealModel <Temporary>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsLoaded>k__BackingField; //Field offset: 0x20

	public static IRevealContainerModel Dummy
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	public private bool IsLoaded
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public InventoryRevealModel Permanent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryRevealModel Temporary
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static InventoryRevealModels() { }

	public InventoryRevealModels() { }

	[CompilerGenerated]
	public static IRevealContainerModel get_Dummy() { }

	[CompilerGenerated]
	public bool get_IsLoaded() { }

	[CompilerGenerated]
	public InventoryRevealModel get_Permanent() { }

	[CompilerGenerated]
	public InventoryRevealModel get_Temporary() { }

	public void Save(ListData<RevealContainerPrefsData> listData) { }

	[CompilerGenerated]
	private void set_IsLoaded(bool value) { }

	public void TryLoad(ListData<RevealContainerPrefsData> listData) { }

}

