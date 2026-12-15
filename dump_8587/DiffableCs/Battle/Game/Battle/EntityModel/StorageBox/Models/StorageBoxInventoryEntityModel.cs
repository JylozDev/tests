namespace Game.Battle.EntityModel.StorageBox.Models;

public class StorageBoxInventoryEntityModel : EntityModel
{
	[CompilerGenerated]
	private readonly StorageBoxInventoryModel <ServerModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly BusySlotsModel <BusySlotsModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ChangedSlotsInventoryModel <ChangedSlotsInventoryModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly InventoryShadowAreaModel <ShadowAreaModel>k__BackingField; //Field offset: 0x30

	public BusySlotsModel BusySlotsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ChangedSlotsInventoryModel ChangedSlotsInventoryModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public StorageBoxInventoryModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InventoryShadowAreaModel ShadowAreaModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public StorageBoxInventoryEntityModel(int id, StorageBoxInventoryModel model) { }

	[CompilerGenerated]
	public BusySlotsModel get_BusySlotsModel() { }

	[CompilerGenerated]
	public ChangedSlotsInventoryModel get_ChangedSlotsInventoryModel() { }

	[CompilerGenerated]
	public StorageBoxInventoryModel get_ServerModel() { }

	[CompilerGenerated]
	public InventoryShadowAreaModel get_ShadowAreaModel() { }

}

