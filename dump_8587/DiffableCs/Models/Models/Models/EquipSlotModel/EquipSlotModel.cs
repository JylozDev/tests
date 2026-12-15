namespace Models.Models.EquipSlotModel;

public class EquipSlotModel : IEquipSlotModel
{
	[CompilerGenerated]
	private readonly EquipSlotDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IInventoryItemModel <ItemModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IDurabilityModel <DurabilityModel>k__BackingField; //Field offset: 0x20

	public override EquipSlotDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IDurabilityModel DurabilityModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool IsBroken
	{
		 get { } //Length: 95
	}

	public override IInventoryItemModel ItemModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EquipSlotModel(EquipSlotData data, EquipSlotDescription description) { }

	[CompilerGenerated]
	public override EquipSlotDescription get_Description() { }

	[CompilerGenerated]
	public override IDurabilityModel get_DurabilityModel() { }

	public override bool get_IsBroken() { }

	[CompilerGenerated]
	public override IInventoryItemModel get_ItemModel() { }

}

