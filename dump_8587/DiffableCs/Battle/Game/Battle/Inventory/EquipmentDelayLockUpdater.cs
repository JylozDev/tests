namespace Game.Battle.Inventory;

public class EquipmentDelayLockUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public EquipmentDelayLockUpdater(BattleCharacterModel serverModel, EquipSlotSoundsViewDescriptions slotSoundsViewDescriptions, GameObject playerSoundView, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

