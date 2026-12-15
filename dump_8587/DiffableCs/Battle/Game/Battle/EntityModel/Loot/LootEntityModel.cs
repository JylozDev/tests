namespace Game.Battle.EntityModel.Loot;

public class LootEntityModel : EntityModel
{
	[CompilerGenerated]
	private readonly ILootModel <ServerModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly LootClientModel <ClientModel>k__BackingField; //Field offset: 0x20

	public LootClientModel ClientModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ILootModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LootEntityModel(int id, ILootModel serverModel) { }

	[CompilerGenerated]
	public LootClientModel get_ClientModel() { }

	[CompilerGenerated]
	public ILootModel get_ServerModel() { }

}

