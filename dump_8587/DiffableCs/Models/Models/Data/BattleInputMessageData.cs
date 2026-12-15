namespace Models.Data;

public class BattleInputMessageData : CompositeData
{
	private readonly IPrimitiveData<Int64> _ts; //Field offset: 0x20
	private readonly IPrimitiveData<Boolean> _isMoveInput; //Field offset: 0x28
	private readonly IPrimitiveData<Single> _x; //Field offset: 0x30
	private readonly IPrimitiveData<Single> _y; //Field offset: 0x38
	private readonly IPrimitiveData<Boolean> _isLookDirectionInput; //Field offset: 0x40
	private readonly IPrimitiveData<Single> _lx; //Field offset: 0x48
	private readonly IPrimitiveData<Single> _ly; //Field offset: 0x50
	private readonly IPrimitiveData<Boolean> _isTiltInput; //Field offset: 0x58
	private readonly IPrimitiveData<Single> _tiltX; //Field offset: 0x60
	private readonly IPrimitiveData<Single> _tiltY; //Field offset: 0x68
	private readonly IPrimitiveData<Boolean> _isShot; //Field offset: 0x70
	private readonly IPrimitiveData<Boolean> _isFirstShotInQueue; //Field offset: 0x78
	private readonly IPrimitiveData<Int32> _shotLookOffset; //Field offset: 0x80
	private readonly IPrimitiveData<Int32> _shotPlayerTimeOffset; //Field offset: 0x88
	private readonly IPrimitiveData<Int32> _shotSimulatedTimeOffset; //Field offset: 0x90
	private readonly IPrimitiveData<Boolean> _isRollbackValue; //Field offset: 0x98
	private readonly IPrimitiveData<Int64> _rollbackValue; //Field offset: 0xA0
	private readonly IPrimitiveData<SprintInputDescription> _sprintInput; //Field offset: 0xA8
	private readonly IPrimitiveData<Boolean> _isWeaponReload; //Field offset: 0xB0
	private readonly IPrimitiveData<Boolean> _isTargetAimingInput; //Field offset: 0xB8
	private readonly IPrimitiveData<Boolean> _targetAiming; //Field offset: 0xC0
	private readonly IPrimitiveData<CrouchInputDescription> _crouchInput; //Field offset: 0xC8
	private readonly IPrimitiveData<Boolean> _isJump; //Field offset: 0xD0
	private readonly IPrimitiveData<QuickSlotDescription> _quickSlot; //Field offset: 0xD8
	private readonly IPrimitiveData<ItemActionTypeDescription> _itemActionInput; //Field offset: 0xE0
	private readonly IPrimitiveData<QuickSlotDescription> _useItemQuickSlotTarget; //Field offset: 0xE8
	private readonly IPrimitiveData<InventorySlotDescription> _useItemInventorySlotTarget; //Field offset: 0xF0
	private readonly IPrimitiveData<UseEntityCommandDescription> _useEntityCommandInput; //Field offset: 0xF8
	private readonly IPrimitiveData<Int32> _useEntityId; //Field offset: 0x100
	private readonly IPrimitiveData<InventoryItemInputDescription> _inventoryItemInput; //Field offset: 0x108
	private readonly IPrimitiveData<ItemActionTypeDescription> _inventoryUseItemActionType; //Field offset: 0x110
	private readonly IPrimitiveData<InventorySlotDescription> _inventoryUseItemSourceInventorySlot; //Field offset: 0x118
	private readonly IPrimitiveData<PocketSlotDescription> _inventoryUseItemSourcePocketSlot; //Field offset: 0x120
	private readonly IPrimitiveData<InventorySlotDescription> _inventoryUseItemTargetInventorySlot; //Field offset: 0x128
	private readonly IPrimitiveData<EquipSlotDescription> _inventoryUseItemTargetEquipSlot; //Field offset: 0x130
	private readonly IPrimitiveData<Boolean> _isStopWeaponReload; //Field offset: 0x138
	private readonly IPrimitiveData<SurrenderInputDescription> _surrenderInput; //Field offset: 0x140
	private readonly IPrimitiveData<Boolean> _isSurrenderCommandInput; //Field offset: 0x148
	private readonly IPrimitiveData<Boolean> _isMeleeAttackInput; //Field offset: 0x150
	private readonly IPrimitiveData<Boolean> _isInteractInput; //Field offset: 0x158
	private readonly IPrimitiveData<Boolean> _isDropCargoInput; //Field offset: 0x160
	private readonly IPrimitiveData<EmotionSlotDescription> _emotionSlotInput; //Field offset: 0x168
	private readonly IPrimitiveData<AimModeDescription> _aimModeInput; //Field offset: 0x170
	private readonly IPrimitiveData<Boolean> _isCarHornInput; //Field offset: 0x178
	private readonly IPrimitiveData<Boolean> _isCarBurnoutInput; //Field offset: 0x180
	private readonly IPrimitiveData<LeftShoulderViewInputDescription> _leftShoulderViewInput; //Field offset: 0x188

	public BattleInputMessageData() { }

	public BattleInputData Get() { }

	public void Set(in BattleInputData inputData) { }

}

