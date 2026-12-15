namespace Game.Battle.QuickSlots;

public class QuickSlotsEquipViewUpdater : IUpdater
{
	private readonly IUpdater _updaters; //Field offset: 0x10

	public QuickSlotsEquipViewUpdater(BattleModel battleModel, IEquipAmmoModel equipAmmoModel, ItemQuickSlotWeaponView weaponFirstView, ItemQuickSlotWeaponView weaponSecondView, InventoryItemViewDescriptions inventoryItemViewDescriptions, BattleCharacterModel serverModel, PlayerClientModel clientModel, UpdaterPool updaterPool, INow now, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

