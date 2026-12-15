namespace Models.Models.PocketsModel;

public class PocketsModel : IPocketsModel
{
	private readonly IInventoryItemModel _beltItemModel; //Field offset: 0x10
	private readonly int _startPocketsCount; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPocketSlotsModel <Slots>k__BackingField; //Field offset: 0x20

	private int AdditionalSlotsCount
	{
		private get { } //Length: 247
	}

	private InventoryItemDescription BeltItem
	{
		private get { } //Length: 181
	}

	public override int Count
	{
		 get { } //Length: 280
	}

	public override IPocketSlotsModel Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override int StartPocketsCount
	{
		 get { } //Length: 4
	}

	public PocketsModel(PocketsData data, IEquipSlotModel beltSlotModel, int startPocketsCount) { }

	private int get_AdditionalSlotsCount() { }

	private InventoryItemDescription get_BeltItem() { }

	public override int get_Count() { }

	[CompilerGenerated]
	public override IPocketSlotsModel get_Slots() { }

	public override int get_StartPocketsCount() { }

	private bool IsSlotInBelt(PocketSlotDescription slot) { }

	public override bool TryGetSlot(PocketSlotDescription slot, out IPocketSlotModel model) { }

}

