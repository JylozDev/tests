namespace Game.Battle.Inventory.DummyInventory;

public class DummyPocketsModel : IPocketsModel
{
	[CompilerGenerated]
	private int <StartPocketsCount>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Count>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly IPocketSlotsModel <Slots>k__BackingField; //Field offset: 0x18

	public override int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override IPocketSlotsModel Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override int StartPocketsCount
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public DummyPocketsModel() { }

	[CompilerGenerated]
	public override int get_Count() { }

	[CompilerGenerated]
	public override IPocketSlotsModel get_Slots() { }

	[CompilerGenerated]
	public override int get_StartPocketsCount() { }

	private bool IsSlotInBelt(PocketSlotDescription slot) { }

	public void Set(IPocketsModel pockets) { }

	[CompilerGenerated]
	public void set_Count(int value) { }

	[CompilerGenerated]
	public void set_StartPocketsCount(int value) { }

	public override bool TryGetSlot(PocketSlotDescription slot, out IPocketSlotModel model) { }

}

