namespace Game.Battle.Inventory;

public class EquipmentSlotDelayLockSoundUpdater : IUpdater
{
	private readonly IEquipSlotModel _slotModel; //Field offset: 0x10
	private readonly EquipSlotsDelaysModel _equipSlotsDelaysModel; //Field offset: 0x18
	private readonly GameObject _playerSoundView; //Field offset: 0x20
	private readonly Event _equipEvent; //Field offset: 0x28
	private readonly Event _unequipEvent; //Field offset: 0x30
	private InventoryItemDescription _itemDescription; //Field offset: 0x38
	private long _slotDelayEndTs; //Field offset: 0x40

	public EquipmentSlotDelayLockSoundUpdater(IEquipSlotModel slotModel, EquipSlotsDelaysModel equipSlotsDelaysModel, GameObject playerSoundView, Event equipEvent, Event unequipEvent, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	public override void Update() { }

}

