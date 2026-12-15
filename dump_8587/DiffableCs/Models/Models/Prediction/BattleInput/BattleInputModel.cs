namespace Models.Prediction.BattleInput;

public class BattleInputModel
{
	private Vector2 _moveDirection; //Field offset: 0x10
	private Vector2 _lookDirection; //Field offset: 0x18
	private Vector2 _tiltDirection; //Field offset: 0x20
	private long _rollbackValue; //Field offset: 0x28
	private bool _targetAiming; //Field offset: 0x30
	[CompilerGenerated]
	private bool <IsForceSendInput>k__BackingField; //Field offset: 0x31
	[CompilerGenerated]
	private bool <IsLookDirectionChanged>k__BackingField; //Field offset: 0x32
	[CompilerGenerated]
	private bool <IsRollbackValueChanged>k__BackingField; //Field offset: 0x33
	[CompilerGenerated]
	private bool <IsShot>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private bool <IsFirstShotInQueue>k__BackingField; //Field offset: 0x35
	[CompilerGenerated]
	private int <ShotLookOffset>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <ShotPlayerTimeOffset>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private int <ShotSimulatedTimeOffset>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private SprintInputDescription <SprintInput>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <IsWeaponReload>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <TargetAimingChanged>k__BackingField; //Field offset: 0x51
	[CompilerGenerated]
	private CrouchInputDescription <CrouchInput>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsJump>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private QuickSlotDescription <QuickSlot>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private ItemActionTypeDescription <ItemActionInput>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private QuickSlotDescription <UseItemQuickSlotTarget>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private InventorySlotDescription <UseItemInventorySlotTarget>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private UseEntityCommandDescription <UseEntityCommandInput>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private int <UseEntityId>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private InventoryItemInputDescription <InventoryItemInput>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private ItemActionTypeDescription <InventoryUseItemActionType>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private InventorySlotDescription <InventoryUseItemSourceInventorySlot>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private PocketSlotDescription <InventoryUseItemSourcePocketSlot>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private InventorySlotDescription <InventoryUseItemTargetInventorySlot>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private EquipSlotDescription <InventoryUseItemTargetEquipSlot>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private bool <IsStopWeaponReload>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private SurrenderInputDescription <SurrenderInput>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private bool <IsSurrenderCommandInput>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private bool <IsInteractInput>k__BackingField; //Field offset: 0xD9
	[CompilerGenerated]
	private bool <IsCarHornInput>k__BackingField; //Field offset: 0xDA
	[CompilerGenerated]
	private bool <IsCarBurnoutInput>k__BackingField; //Field offset: 0xDB
	[CompilerGenerated]
	private bool <IsMeleeAttackInput>k__BackingField; //Field offset: 0xDC
	[CompilerGenerated]
	private bool <IsDropCargoInput>k__BackingField; //Field offset: 0xDD
	[CompilerGenerated]
	private EmotionSlotDescription <EmotionSlotInput>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private AimModeDescription <AimModeInput>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private LeftShoulderViewInputDescription <LeftShoulderViewInput>k__BackingField; //Field offset: 0xF0

	public AimModeDescription AimModeInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public CrouchInputDescription CrouchInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public EmotionSlotDescription EmotionSlotInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public bool HasNewInput
	{
		 get { } //Length: 57
	}

	public InventoryItemInputDescription InventoryItemInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public ItemActionTypeDescription InventoryUseItemActionType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public InventorySlotDescription InventoryUseItemSourceInventorySlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public PocketSlotDescription InventoryUseItemSourcePocketSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public EquipSlotDescription InventoryUseItemTargetEquipSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public InventorySlotDescription InventoryUseItemTargetInventorySlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public bool IsCarBurnoutInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool IsCarHornInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool IsDropCargoInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool IsFirstShotInQueue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsForceSendInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsInteractInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool IsJump
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private bool IsLookDirectionChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsMeleeAttackInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool IsMoveDirectionChanged
	{
		 get { } //Length: 73
	}

	public private bool IsRollbackValueChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool IsShot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsStopWeaponReload
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool IsSurrenderCommandInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool IsTiltDirectionChanged
	{
		 get { } //Length: 73
	}

	public bool IsWeaponReload
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ItemActionTypeDescription ItemActionInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LeftShoulderViewInputDescription LeftShoulderViewInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Vector2 LookDirection
	{
		 get { } //Length: 19
		 set { } //Length: 241
	}

	public Vector2 MoveDirection
	{
		 get { } //Length: 19
		 set { } //Length: 5
	}

	public QuickSlotDescription QuickSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public long RollbackValue
	{
		 get { } //Length: 5
		 set { } //Length: 9
	}

	public int ShotLookOffset
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int ShotPlayerTimeOffset
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int ShotSimulatedTimeOffset
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public SprintInputDescription SprintInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SurrenderInputDescription SurrenderInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public bool TargetAiming
	{
		 get { } //Length: 5
		 set { } //Length: 8
	}

	public bool TargetAimingChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Vector2 TiltDirection
	{
		 get { } //Length: 19
		 set { } //Length: 5
	}

	public UseEntityCommandDescription UseEntityCommandInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public int UseEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public InventorySlotDescription UseItemInventorySlotTarget
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public QuickSlotDescription UseItemQuickSlotTarget
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public BattleInputModel() { }

	[CompilerGenerated]
	public AimModeDescription get_AimModeInput() { }

	[CompilerGenerated]
	public CrouchInputDescription get_CrouchInput() { }

	[CompilerGenerated]
	public EmotionSlotDescription get_EmotionSlotInput() { }

	public bool get_HasNewInput() { }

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
	public bool get_IsForceSendInput() { }

	[CompilerGenerated]
	public bool get_IsInteractInput() { }

	[CompilerGenerated]
	public bool get_IsJump() { }

	[CompilerGenerated]
	public bool get_IsLookDirectionChanged() { }

	[CompilerGenerated]
	public bool get_IsMeleeAttackInput() { }

	public bool get_IsMoveDirectionChanged() { }

	[CompilerGenerated]
	public bool get_IsRollbackValueChanged() { }

	[CompilerGenerated]
	public bool get_IsShot() { }

	[CompilerGenerated]
	public bool get_IsStopWeaponReload() { }

	[CompilerGenerated]
	public bool get_IsSurrenderCommandInput() { }

	public bool get_IsTiltDirectionChanged() { }

	[CompilerGenerated]
	public bool get_IsWeaponReload() { }

	[CompilerGenerated]
	public ItemActionTypeDescription get_ItemActionInput() { }

	[CompilerGenerated]
	public LeftShoulderViewInputDescription get_LeftShoulderViewInput() { }

	public Vector2 get_LookDirection() { }

	public Vector2 get_MoveDirection() { }

	[CompilerGenerated]
	public QuickSlotDescription get_QuickSlot() { }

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

	public bool get_TargetAiming() { }

	[CompilerGenerated]
	public bool get_TargetAimingChanged() { }

	public Vector2 get_TiltDirection() { }

	[CompilerGenerated]
	public UseEntityCommandDescription get_UseEntityCommandInput() { }

	[CompilerGenerated]
	public int get_UseEntityId() { }

	[CompilerGenerated]
	public InventorySlotDescription get_UseItemInventorySlotTarget() { }

	[CompilerGenerated]
	public QuickSlotDescription get_UseItemQuickSlotTarget() { }

	public void Reset() { }

	[CompilerGenerated]
	public void set_AimModeInput(AimModeDescription value) { }

	[CompilerGenerated]
	public void set_CrouchInput(CrouchInputDescription value) { }

	[CompilerGenerated]
	public void set_EmotionSlotInput(EmotionSlotDescription value) { }

	[CompilerGenerated]
	public void set_InventoryItemInput(InventoryItemInputDescription value) { }

	[CompilerGenerated]
	public void set_InventoryUseItemActionType(ItemActionTypeDescription value) { }

	[CompilerGenerated]
	public void set_InventoryUseItemSourceInventorySlot(InventorySlotDescription value) { }

	[CompilerGenerated]
	public void set_InventoryUseItemSourcePocketSlot(PocketSlotDescription value) { }

	[CompilerGenerated]
	public void set_InventoryUseItemTargetEquipSlot(EquipSlotDescription value) { }

	[CompilerGenerated]
	public void set_InventoryUseItemTargetInventorySlot(InventorySlotDescription value) { }

	[CompilerGenerated]
	public void set_IsCarBurnoutInput(bool value) { }

	[CompilerGenerated]
	public void set_IsCarHornInput(bool value) { }

	[CompilerGenerated]
	public void set_IsDropCargoInput(bool value) { }

	[CompilerGenerated]
	public void set_IsFirstShotInQueue(bool value) { }

	[CompilerGenerated]
	public void set_IsForceSendInput(bool value) { }

	[CompilerGenerated]
	public void set_IsInteractInput(bool value) { }

	[CompilerGenerated]
	public void set_IsJump(bool value) { }

	[CompilerGenerated]
	private void set_IsLookDirectionChanged(bool value) { }

	[CompilerGenerated]
	public void set_IsMeleeAttackInput(bool value) { }

	[CompilerGenerated]
	private void set_IsRollbackValueChanged(bool value) { }

	[CompilerGenerated]
	public void set_IsShot(bool value) { }

	[CompilerGenerated]
	public void set_IsStopWeaponReload(bool value) { }

	[CompilerGenerated]
	public void set_IsSurrenderCommandInput(bool value) { }

	[CompilerGenerated]
	public void set_IsWeaponReload(bool value) { }

	[CompilerGenerated]
	public void set_ItemActionInput(ItemActionTypeDescription value) { }

	[CompilerGenerated]
	public void set_LeftShoulderViewInput(LeftShoulderViewInputDescription value) { }

	public void set_LookDirection(Vector2 value) { }

	public void set_MoveDirection(Vector2 value) { }

	[CompilerGenerated]
	public void set_QuickSlot(QuickSlotDescription value) { }

	public void set_RollbackValue(long value) { }

	[CompilerGenerated]
	public void set_ShotLookOffset(int value) { }

	[CompilerGenerated]
	public void set_ShotPlayerTimeOffset(int value) { }

	[CompilerGenerated]
	public void set_ShotSimulatedTimeOffset(int value) { }

	[CompilerGenerated]
	public void set_SprintInput(SprintInputDescription value) { }

	[CompilerGenerated]
	public void set_SurrenderInput(SurrenderInputDescription value) { }

	public void set_TargetAiming(bool value) { }

	[CompilerGenerated]
	public void set_TargetAimingChanged(bool value) { }

	public void set_TiltDirection(Vector2 value) { }

	[CompilerGenerated]
	public void set_UseEntityCommandInput(UseEntityCommandDescription value) { }

	[CompilerGenerated]
	public void set_UseEntityId(int value) { }

	[CompilerGenerated]
	public void set_UseItemInventorySlotTarget(InventorySlotDescription value) { }

	[CompilerGenerated]
	public void set_UseItemQuickSlotTarget(QuickSlotDescription value) { }

	public bool TryGetInputData(long ts, out BattleInputData inputData) { }

}

