namespace Game.Battle.EntityModel.Player;

public class PlayerEntityModel : EntityModel
{
	[CompilerGenerated]
	private readonly PlayerClientModel <ClientModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly BattleCharacterModel <ServerModel>k__BackingField; //Field offset: 0x20
	public readonly long PublicId; //Field offset: 0x28

	public PlayerClientModel ClientModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleCharacterModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerEntityModel(int id, GlobalModel globalModel, BattleCharacterModel serverModel, BattleCharacterSlotModel battleCharacterSlotModel, SettlementBonusModel settlementBonusModel, LocationDescription locationDescription, InventoryModels inventoryModels, WorldEntitiesModel worldEntitiesModel, ISetNow now, DirtyCashModel laptopDirtyCashModel) { }

	[CompilerGenerated]
	public PlayerClientModel get_ClientModel() { }

	[CompilerGenerated]
	public BattleCharacterModel get_ServerModel() { }

}

