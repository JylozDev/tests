namespace Models.Prediction;

[IsReadOnly]
public struct BattleInputData
{
	[CompilerGenerated]
	private readonly long <Ts>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly bool <IsMoveInput>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly float <X>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private readonly float <Y>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsLookDirectionInput>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly float <Lx>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <Ly>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly bool <IsTiltInput>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <TiltX>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly float <TiltY>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsShotInput>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly bool <IsFirstShotInQueue>k__BackingField; //Field offset: 0x2D
	[CompilerGenerated]
	private readonly int <ShotPlayerTimeOffset>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <ShotSimulatedTimeOffset>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly int <ShotLookOffset>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly bool <IsRollbackValueInput>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly long <RollbackValue>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly SprintInputDescription <SprintInput>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly bool <IsWeaponReloadInput>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly bool <IsTargetAimingInput>k__BackingField; //Field offset: 0x51
	[CompilerGenerated]
	private readonly bool <TargetAiming>k__BackingField; //Field offset: 0x52
	[CompilerGenerated]
	private readonly CrouchInputDescription <CrouchInput>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly bool <IsJump>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly bool <IsCarHornInput>k__BackingField; //Field offset: 0x61
	[CompilerGenerated]
	private readonly bool <IsCarBurnoutInput>k__BackingField; //Field offset: 0x62
	[CompilerGenerated]
	private readonly QuickSlotDescription <QuickSlot>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly ItemActionTypeDescription <ItemActionInput>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly QuickSlotDescription <UseItemQuickSlotTarget>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly InventorySlotDescription <UseItemInventorySlotTarget>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly UseEntityCommandDescription <UseEntityCommandInput>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly int <UseEntityId>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly InventoryItemInputDescription <InventoryItemInput>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly ItemActionTypeDescription <InventoryUseItemActionType>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly InventorySlotDescription <InventoryUseItemSourceInventorySlot>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly PocketSlotDescription <InventoryUseItemSourcePocketSlot>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly InventorySlotDescription <InventoryUseItemTargetInventorySlot>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly EquipSlotDescription <InventoryUseItemTargetEquipSlot>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly bool <IsStopWeaponReload>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly SurrenderInputDescription <SurrenderInput>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly bool <IsSurrenderCommandInput>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly bool <IsInteractInput>k__BackingField; //Field offset: 0xD9
	[CompilerGenerated]
	private readonly bool <IsMeleeAttackInput>k__BackingField; //Field offset: 0xDA
	[CompilerGenerated]
	private readonly bool <IsDropCargoInput>k__BackingField; //Field offset: 0xDB
	[CompilerGenerated]
	private readonly EmotionSlotDescription <EmotionSlotInput>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly AimModeDescription <AimModeInput>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly LeftShoulderViewInputDescription <LeftShoulderViewInput>k__BackingField; //Field offset: 0xF0

	public AimModeDescription AimModeInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CrouchInputDescription CrouchInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EmotionSlotDescription EmotionSlotInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InventoryItemInputDescription InventoryItemInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ItemActionTypeDescription InventoryUseItemActionType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InventorySlotDescription InventoryUseItemSourceInventorySlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PocketSlotDescription InventoryUseItemSourcePocketSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public EquipSlotDescription InventoryUseItemTargetEquipSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InventorySlotDescription InventoryUseItemTargetInventorySlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsCarBurnoutInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsCarHornInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsDropCargoInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsFirstShotInQueue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsInteractInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsJump
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsLookDirectionInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsMeleeAttackInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsMoveInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsRollbackValueInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsShotInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsStopWeaponReload
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsSurrenderCommandInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool IsTargetAimingInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsTiltInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsWeaponReloadInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ItemActionTypeDescription ItemActionInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LeftShoulderViewInputDescription LeftShoulderViewInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float Lx
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float Ly
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public QuickSlotDescription QuickSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long RollbackValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int ShotLookOffset
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int ShotPlayerTimeOffset
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int ShotSimulatedTimeOffset
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public SprintInputDescription SprintInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SurrenderInputDescription SurrenderInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool TargetAiming
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float TiltX
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float TiltY
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public long Ts
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public UseEntityCommandDescription UseEntityCommandInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int UseEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 7
	}

	public InventorySlotDescription UseItemInventorySlotTarget
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public QuickSlotDescription UseItemQuickSlotTarget
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float X
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float Y
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public BattleInputData(long ts, bool isMoveInput, float x, float y, bool isLookDirectionInput, float lx, float ly, bool isTiltInput, float tiltX, float tiltY, bool isShotInput, bool isFirstShotInQueue, int shotLookOffset, int shotPlayerTimeOffset, int shotSimulatedTimeOffset, bool isRollbackValueInput, long rollbackValue, SprintInputDescription sprintInput, bool isWeaponReloadInput, bool isTargetAimingInput, bool targetAiming, CrouchInputDescription crouchInput, bool isJump, QuickSlotDescription quickSlot, ItemActionTypeDescription itemActionInput, QuickSlotDescription useItemQuickSlotTarget, InventorySlotDescription useItemInventorySlotTarget, UseEntityCommandDescription useEntityCommandInput, int useEntityId, InventoryItemInputDescription inventoryItemInput, ItemActionTypeDescription inventoryUseItemActionType, InventorySlotDescription inventoryUseItemSourceInventorySlot, PocketSlotDescription inventoryUseItemSourcePocketSlot, InventorySlotDescription inventoryUseItemTargetInventorySlot, EquipSlotDescription inventoryUseItemTargetEquipSlot, bool isStopWeaponReload, SurrenderInputDescription surrenderInput, bool isSurrenderCommandInput, bool isMeleeAttackInput, bool isInteractInput, bool isDropCargoInput, EmotionSlotDescription emotionSlotInput, AimModeDescription aimModeInput, bool isCarHornInput, bool isCarBurnoutInput, LeftShoulderViewInputDescription leftShoulderViewInput) { }

	[CompilerGenerated]
	public AimModeDescription get_AimModeInput() { }

	[CompilerGenerated]
	public CrouchInputDescription get_CrouchInput() { }

	[CompilerGenerated]
	public EmotionSlotDescription get_EmotionSlotInput() { }

	[CompilerGenerated]
	public InventoryItemInputDescription get_InventoryItemInput() { }

	[CompilerGenerated]
	public ItemActionTypeDescription get_InventoryUseItemActionType() { }

	[CompilerGenerated]
	public InventorySlotDescription get_InventoryUseItemSourceInventorySlot() { }

	[CompilerGenerated]
	public PocketSlotDescription get_InventoryUseItemSourcePocketSlot() { }

	[CompilerGenerated]
	public EquipSlotDescription get_InventoryUseItemTargetEquipSlot() { }

	[CompilerGenerated]
	public InventorySlotDescription get_InventoryUseItemTargetInventorySlot() { }

	[CompilerGenerated]
	public bool get_IsCarBurnoutInput() { }

	[CompilerGenerated]
	public bool get_IsCarHornInput() { }

	[CompilerGenerated]
	public bool get_IsDropCargoInput() { }

	[CompilerGenerated]
	public bool get_IsFirstShotInQueue() { }

	[CompilerGenerated]
	public bool get_IsInteractInput() { }

	[CompilerGenerated]
	public bool get_IsJump() { }

	[CompilerGenerated]
	public bool get_IsLookDirectionInput() { }

	[CompilerGenerated]
	public bool get_IsMeleeAttackInput() { }

	[CompilerGenerated]
	public bool get_IsMoveInput() { }

	[CompilerGenerated]
	public bool get_IsRollbackValueInput() { }

	[CompilerGenerated]
	public bool get_IsShotInput() { }

	[CompilerGenerated]
	public bool get_IsStopWeaponReload() { }

	[CompilerGenerated]
	public bool get_IsSurrenderCommandInput() { }

	[CompilerGenerated]
	public bool get_IsTargetAimingInput() { }

	[CompilerGenerated]
	public bool get_IsTiltInput() { }

	[CompilerGenerated]
	public bool get_IsWeaponReloadInput() { }

	[CompilerGenerated]
	public ItemActionTypeDescription get_ItemActionInput() { }

	[CompilerGenerated]
	public LeftShoulderViewInputDescription get_LeftShoulderViewInput() { }

	[CompilerGenerated]
	public float get_Lx() { }

	[CompilerGenerated]
	public float get_Ly() { }

	[CompilerGenerated]
	public QuickSlotDescription get_QuickSlot() { }

	[CompilerGenerated]
	public long get_RollbackValue() { }

	[CompilerGenerated]
	public int get_ShotLookOffset() { }

	[CompilerGenerated]
	public int get_ShotPlayerTimeOffset() { }

	[CompilerGenerated]
	public int get_ShotSimulatedTimeOffset() { }

	[CompilerGenerated]
	public SprintInputDescription get_SprintInput() { }

	[CompilerGenerated]
	public SurrenderInputDescription get_SurrenderInput() { }

	[CompilerGenerated]
	public bool get_TargetAiming() { }

	[CompilerGenerated]
	public float get_TiltX() { }

	[CompilerGenerated]
	public float get_TiltY() { }

	[CompilerGenerated]
	public long get_Ts() { }

	[CompilerGenerated]
	public UseEntityCommandDescription get_UseEntityCommandInput() { }

	[CompilerGenerated]
	public int get_UseEntityId() { }

	[CompilerGenerated]
	public InventorySlotDescription get_UseItemInventorySlotTarget() { }

	[CompilerGenerated]
	public QuickSlotDescription get_UseItemQuickSlotTarget() { }

	[CompilerGenerated]
	public float get_X() { }

	[CompilerGenerated]
	public float get_Y() { }

	public bool HasInput() { }

}

