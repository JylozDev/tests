namespace Game.Battle.CollectionDialog;

public class ChipsInventoryModel : IInventoryModel
{
	[CompilerGenerated]
	private readonly CharacterRouletteRewardModel <Model>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IInventorySlotsModel <Slots>k__BackingField; //Field offset: 0x18

	public override InventoryCellsSizeDescription Description
	{
		 get { } //Length: 82
	}

	public override int LinesCount
	{
		 get { } //Length: 91
	}

	public CharacterRouletteRewardModel Model
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IInventorySlotsModel Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override int TakeOnlyLinesCount
	{
		 get { } //Length: 3
	}

	public ChipsInventoryModel(CharacterRouletteRewardModel model) { }

	public override InventoryCellsSizeDescription get_Description() { }

	public override int get_LinesCount() { }

	[CompilerGenerated]
	public CharacterRouletteRewardModel get_Model() { }

	[CompilerGenerated]
	public override IInventorySlotsModel get_Slots() { }

	public override int get_TakeOnlyLinesCount() { }

	public override bool TryGetSlot(InventorySlotDescription slot, out IInventorySlotModel slotModel) { }

}

