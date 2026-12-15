namespace Models.Models.BattleCharacterPrivate;

public class BattleCharacterPrivateModel
{
	[CompilerGenerated]
	private readonly IEventModel <ShotInput>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IEventModel <ShotEvent>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IEventModel <DamagedEvent>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IEventModel <WeaponReloadEvent>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IEventModel <JumpInput>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IEventModel <SelectNotEmptyQuickSlotEvent>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IEventModel <LeaveEvent>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IEventModel <LeaveHideObjectEvent>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IEventModel <SurrenderCommandEvent>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IEventModel <FinishArrestEvent>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IEventModel <BecomeRobberEvent>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IEventModel <WarpedEvent>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IEventModel <MeleeAttackEvent>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IEventModel <ForceKnockoutEndEvent>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IEventModel <DropCargoEvent>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IEventModel <SuicideEvent>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IEventModel <KnockedOutByFallDamage>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {null, null, null, "isFree"})]
	private readonly RequestModel<ValueTuple`4<OutbuildingSlotDescription, FirstAidCabinetSlotDescription, CopPresetDescription, Boolean>> <RespawnRequest>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly RequestModel<InventoryUseItemInputInfo> <InventoryUseItemRequest>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly RequestModel<ValueTuple`2<Vector3, Vector3>> <TeleportRequest>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly RequestModel<SprintInputDescription> <SprintRequest>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly RequestModel<CrouchInputDescription> <CrouchRequest>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly RequestModel<QuickSlotDescription> <SelectQuickSlotRequest>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly RequestModel<ItemActionTypeDescription> <ItemActionRequest>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly RequestModel<ValueTuple`2<UseEntityCommandDescription, Int32>> <UseEntityRequest>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly RequestModel<PlayerRoleDescription> <RemoveRequest>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly RequestModel<LocationHideObjectDescription> <TeleportIntoHideObject>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly RequestModel<Unit> <TeleportOutOfHideObject>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly RequestModel<SurrenderInputDescription> <SurrenderRequest>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly RequestModel<Int32> <InteractRequest>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly RequestModel<Vector3> <KnockdownRequest>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly RequestModel<FallDamageTrackRequestDescription> <FallDamageTrackRequest>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly RequestModel<Single> <FallDamageRequest>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly RequestModel<ValueTuple`3<GrenadeDescription, Vector3, Vector3>> <ThrowGrenadeRequest>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly RequestModel<Int32> <PutCargoInInventoryRequest>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly RequestModel<AimModeDescription> <AimModeRequest>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly RequestModel<LeftShoulderViewInputDescription> <LeftShoulderViewRequest>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly RequestModel<EmotionDescription> <EmotionRequest>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly RequestModel<ValueTuple`2<CargoProductionWorkbenchInputDescription, Int32>> <CargoProductionWorkbenchInputRequest>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly RequestModel<ValueTuple`3<ProlongedInteractionInputDescription, MutuallyExclusiveProcessesDescription, Int32>> <ProlongedInteractionRequest>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly IInventoryModel <Inventory>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly IEquipSlotsModel <EquipSlots>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly IEquipAmmoModel <EquipAmmo>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private readonly InitArmorModel <InitArmorModel>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private readonly IPocketsModel <Pockets>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private readonly ArmorModel <Armor>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private readonly EquipSlotsDelaysModel <EquipSlotsDelays>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private readonly TakeInHandsIntentionOnEquipDelayEndsModel <TakeInHandsIntentionOnEquipDelayEnds>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private readonly SelectedQuickSlotModel <SelectedQuickSlot>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private readonly WeaponMagazineModel <Magazine>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private readonly ContextMenuUseItemModel <ContextMenuUseItemModel>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private readonly QuickSlotsModel <QuickSlots>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private readonly HealthModel <Health>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private readonly ReloadParamsModel <ReloadParamsModel>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private readonly CharacterInterruptModel <InterruptModel>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <IndexRollback>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private readonly DamageModel <DamageModel>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private readonly SprintModel <SprintModel>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private readonly IntentionModel <ReloadIntention>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <TargetAiming>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	private readonly AimingModel <Aiming>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	private readonly AimStateModel <AimStateModel>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	private readonly IPrimitiveModel<AimModeDescription> <AimModeModel>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	private readonly HitsModel <HitsModel>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <NonLethalHitTs>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	private readonly RandomModel <Random>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	private readonly WeaponSpreadArgsModel <WeaponSpreadArgsModel>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	private readonly IPrimitiveModel<Single> <WeaponSpread>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	private readonly IntentionModel <CrouchIntention>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <CheatSprintEnabled>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <CheatReduceIncomeDamageToOneEnabled>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <MovementInertiaDisabledByCheat>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <CheatReduceIncomeDetentionPointsToOneEnabled>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private readonly VehicleLeaveModel <VehicleLeave>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private readonly InventoryUseItemModel <InventoryUseItemModel>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	private readonly CopInfoModel <CopInfoModel>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	private readonly CharacterHideObjectStateModel <HideObjectStateModel>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	private readonly SurrenderModel <SurrenderModel>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <TeleportTs>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	private readonly InteractModel <InteractModel>k__BackingField; //Field offset: 0x288
	[CompilerGenerated]
	private readonly LastQuickSlotModel <LastQuickSlotModel>k__BackingField; //Field offset: 0x290
	[CompilerGenerated]
	private readonly FallDamageTrackModel <FallDamageTrack>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private readonly UsableItemCooldownModel <UsableItemCooldownModel>k__BackingField; //Field offset: 0x2A0
	[CompilerGenerated]
	private readonly ThrowableItemCooldownModel <ThrowableItemCooldownModel>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	private readonly ITimeEffectsModel <TimeEffectsModel>k__BackingField; //Field offset: 0x2B0
	[CompilerGenerated]
	private readonly BlindedStateModel <BlindedState>k__BackingField; //Field offset: 0x2B8
	[CompilerGenerated]
	private readonly CharacterMainMenuExitModel <MainMenuExitModel>k__BackingField; //Field offset: 0x2C0
	[CompilerGenerated]
	private readonly MoveSpeedModel <MoveSpeedModel>k__BackingField; //Field offset: 0x2C8
	[CompilerGenerated]
	private readonly BattleCharacterCameraModel <CameraModel>k__BackingField; //Field offset: 0x2D0
	[CompilerGenerated]
	private readonly CharacterControllerModel <CharacterController>k__BackingField; //Field offset: 0x2D8
	[CompilerGenerated]
	private readonly IPrimitiveModel<PlayerLeaveBattleReasonDescription> <PlayerLeaveBattleReasonModel>k__BackingField; //Field offset: 0x2E0
	[CompilerGenerated]
	private readonly BattleCharacterStaminaModel <Stamina>k__BackingField; //Field offset: 0x2E8
	[CompilerGenerated]
	private readonly BattleCharacterStaminaDamageModel <StaminaDamage>k__BackingField; //Field offset: 0x2F0
	[CompilerGenerated]
	private readonly VelocityDamageModel <VelocityDamage>k__BackingField; //Field offset: 0x2F8
	[CompilerGenerated]
	private readonly DetentionPointsModel <DetentionPoints>k__BackingField; //Field offset: 0x300
	[CompilerGenerated]
	private readonly BattleCharacterDamageZoneModel <DamageZone>k__BackingField; //Field offset: 0x308

	public AimingModel Aiming
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<AimModeDescription> AimModeModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<AimModeDescription> AimModeRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public AimStateModel AimStateModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ArmorModel Armor
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventModel BecomeRobberEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BlindedStateModel BlindedState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterCameraModel CameraModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<ValueTuple`2<CargoProductionWorkbenchInputDescription, Int32>> CargoProductionWorkbenchInputRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterControllerModel CharacterController
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> CheatReduceIncomeDamageToOneEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> CheatReduceIncomeDetentionPointsToOneEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> CheatSprintEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ContextMenuUseItemModel ContextMenuUseItemModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CopInfoModel CopInfoModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IntentionModel CrouchIntention
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<CrouchInputDescription> CrouchRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventModel DamagedEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DamageModel DamageModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterDamageZoneModel DamageZone
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DetentionPointsModel DetentionPoints
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventModel DropCargoEvent
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<EmotionDescription> EmotionRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEquipAmmoModel EquipAmmo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEquipSlotsModel EquipSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public EquipSlotsDelaysModel EquipSlotsDelays
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<Single> FallDamageRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public FallDamageTrackModel FallDamageTrack
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<FallDamageTrackRequestDescription> FallDamageTrackRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventModel FinishArrestEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IEventModel ForceKnockoutEndEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HealthModel Health
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterHideObjectStateModel HideObjectStateModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HitsModel HitsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int64> IndexRollback
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InitArmorModel InitArmorModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InteractModel InteractModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<Int32> InteractRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterInterruptModel InterruptModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IInventoryModel Inventory
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InventoryUseItemModel InventoryUseItemModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<InventoryUseItemInputInfo> InventoryUseItemRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<ItemActionTypeDescription> ItemActionRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventModel JumpInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RequestModel<Vector3> KnockdownRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventModel KnockedOutByFallDamage
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LastQuickSlotModel LastQuickSlotModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventModel LeaveEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IEventModel LeaveHideObjectEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RequestModel<LeftShoulderViewInputDescription> LeftShoulderViewRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WeaponMagazineModel Magazine
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterMainMenuExitModel MainMenuExitModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventModel MeleeAttackEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Boolean> MovementInertiaDisabledByCheat
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MoveSpeedModel MoveSpeedModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> NonLethalHitTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<PlayerLeaveBattleReasonDescription> PlayerLeaveBattleReasonModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPocketsModel Pockets
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<ValueTuple`3<ProlongedInteractionInputDescription, MutuallyExclusiveProcessesDescription, Int32>> ProlongedInteractionRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<Int32> PutCargoInInventoryRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public QuickSlotsModel QuickSlots
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RandomModel Random
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IntentionModel ReloadIntention
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReloadParamsModel ReloadParamsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<PlayerRoleDescription> RemoveRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {null, null, null, "isFree"})]
	public RequestModel<ValueTuple`4<OutbuildingSlotDescription, FirstAidCabinetSlotDescription, CopPresetDescription, Boolean>> RespawnRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SelectedQuickSlotModel SelectedQuickSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventModel SelectNotEmptyQuickSlotEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RequestModel<QuickSlotDescription> SelectQuickSlotRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventModel ShotEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IEventModel ShotInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SprintModel SprintModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<SprintInputDescription> SprintRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterStaminaModel Stamina
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterStaminaDamageModel StaminaDamage
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventModel SuicideEvent
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventModel SurrenderCommandEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SurrenderModel SurrenderModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<SurrenderInputDescription> SurrenderRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TakeInHandsIntentionOnEquipDelayEndsModel TakeInHandsIntentionOnEquipDelayEnds
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> TargetAiming
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<LocationHideObjectDescription> TeleportIntoHideObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<Unit> TeleportOutOfHideObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<ValueTuple`2<Vector3, Vector3>> TeleportRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int64> TeleportTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ThrowableItemCooldownModel ThrowableItemCooldownModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<ValueTuple`3<GrenadeDescription, Vector3, Vector3>> ThrowGrenadeRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ITimeEffectsModel TimeEffectsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UsableItemCooldownModel UsableItemCooldownModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RequestModel<ValueTuple`2<UseEntityCommandDescription, Int32>> UseEntityRequest
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VehicleLeaveModel VehicleLeave
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VelocityDamageModel VelocityDamage
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventModel WarpedEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IEventModel WeaponReloadEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Single> WeaponSpread
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WeaponSpreadArgsModel WeaponSpreadArgsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterPrivateModel(int id, BattleCharacterConfig config, BattleCharacterData data, IWeaponModel weaponModel, IPrimitiveModel<Boolean> isDead, IPrimitiveModel<Boolean> isBackgroundReload, IPrimitiveModel<Boolean> isSprintingModel, IPrimitiveModel<BlindedEffectDescription> blindedEffectModel, CharacterSpeedModel characterSpeedModel, IMoveDirectionModel moveDirectionModel, CrouchModel crouchModel, BodyIdModel bodyIdModel, ICapsuleColliderParamsModel capsuleColliderParams, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, CharacterControllerGroundModel characterControllerGroundModel, CharacterControllerWaterModel characterControllerWaterModel, GroundConstraintsModel groundConstraintsModel, WaterConstraintsModel waterConstraintsModel, FireModel fireModel, WeaponReloadModel weaponReloadModel, BecomeRobberModel becomeRobberModel, ArrestTargetModel arrestTargetModel, MeleeAttackModel meleeAttackModel, BattleStanceModel battleStanceModel, BreakColliderModel breakColliderModel, KnockdownModel knockdownModel, ArmedModel armedModel, EmotionModel emotionModel, ItemInHandsModel itemInHandsModel, ItemActionProcessModel itemActionProcessModel, CharacterHideObjectStateModel hideObjectStateModel, SurrenderStateModel surrenderStateModel, EventsModel events, CharacterImmuneStateModel immuneStateModel, IPrimitiveModel<Boolean> isLeftShoulderView, BattleCharacterHoldingCellModel holdingCellModel, ProlongedInteractionModel prolongedInteractionModel) { }

	[CompilerGenerated]
	public AimingModel get_Aiming() { }

	[CompilerGenerated]
	public IPrimitiveModel<AimModeDescription> get_AimModeModel() { }

	[CompilerGenerated]
	public RequestModel<AimModeDescription> get_AimModeRequest() { }

	[CompilerGenerated]
	public AimStateModel get_AimStateModel() { }

	[CompilerGenerated]
	public ArmorModel get_Armor() { }

	[CompilerGenerated]
	public IEventModel get_BecomeRobberEvent() { }

	[CompilerGenerated]
	public BlindedStateModel get_BlindedState() { }

	[CompilerGenerated]
	public BattleCharacterCameraModel get_CameraModel() { }

	[CompilerGenerated]
	public RequestModel<ValueTuple`2<CargoProductionWorkbenchInputDescription, Int32>> get_CargoProductionWorkbenchInputRequest() { }

	[CompilerGenerated]
	public CharacterControllerModel get_CharacterController() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_CheatReduceIncomeDamageToOneEnabled() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_CheatReduceIncomeDetentionPointsToOneEnabled() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_CheatSprintEnabled() { }

	[CompilerGenerated]
	public ContextMenuUseItemModel get_ContextMenuUseItemModel() { }

	[CompilerGenerated]
	public CopInfoModel get_CopInfoModel() { }

	[CompilerGenerated]
	public IntentionModel get_CrouchIntention() { }

	[CompilerGenerated]
	public RequestModel<CrouchInputDescription> get_CrouchRequest() { }

	[CompilerGenerated]
	public IEventModel get_DamagedEvent() { }

	[CompilerGenerated]
	public DamageModel get_DamageModel() { }

	[CompilerGenerated]
	public BattleCharacterDamageZoneModel get_DamageZone() { }

	[CompilerGenerated]
	public DetentionPointsModel get_DetentionPoints() { }

	[CompilerGenerated]
	public IEventModel get_DropCargoEvent() { }

	[CompilerGenerated]
	public RequestModel<EmotionDescription> get_EmotionRequest() { }

	[CompilerGenerated]
	public IEquipAmmoModel get_EquipAmmo() { }

	[CompilerGenerated]
	public IEquipSlotsModel get_EquipSlots() { }

	[CompilerGenerated]
	public EquipSlotsDelaysModel get_EquipSlotsDelays() { }

	[CompilerGenerated]
	public RequestModel<Single> get_FallDamageRequest() { }

	[CompilerGenerated]
	public FallDamageTrackModel get_FallDamageTrack() { }

	[CompilerGenerated]
	public RequestModel<FallDamageTrackRequestDescription> get_FallDamageTrackRequest() { }

	[CompilerGenerated]
	public IEventModel get_FinishArrestEvent() { }

	[CompilerGenerated]
	public IEventModel get_ForceKnockoutEndEvent() { }

	[CompilerGenerated]
	public HealthModel get_Health() { }

	[CompilerGenerated]
	public CharacterHideObjectStateModel get_HideObjectStateModel() { }

	[CompilerGenerated]
	public HitsModel get_HitsModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_IndexRollback() { }

	[CompilerGenerated]
	public InitArmorModel get_InitArmorModel() { }

	[CompilerGenerated]
	public InteractModel get_InteractModel() { }

	[CompilerGenerated]
	public RequestModel<Int32> get_InteractRequest() { }

	[CompilerGenerated]
	public CharacterInterruptModel get_InterruptModel() { }

	[CompilerGenerated]
	public IInventoryModel get_Inventory() { }

	[CompilerGenerated]
	public InventoryUseItemModel get_InventoryUseItemModel() { }

	[CompilerGenerated]
	public RequestModel<InventoryUseItemInputInfo> get_InventoryUseItemRequest() { }

	[CompilerGenerated]
	public RequestModel<ItemActionTypeDescription> get_ItemActionRequest() { }

	[CompilerGenerated]
	public IEventModel get_JumpInput() { }

	[CompilerGenerated]
	public RequestModel<Vector3> get_KnockdownRequest() { }

	[CompilerGenerated]
	public IEventModel get_KnockedOutByFallDamage() { }

	[CompilerGenerated]
	public LastQuickSlotModel get_LastQuickSlotModel() { }

	[CompilerGenerated]
	public IEventModel get_LeaveEvent() { }

	[CompilerGenerated]
	public IEventModel get_LeaveHideObjectEvent() { }

	[CompilerGenerated]
	public RequestModel<LeftShoulderViewInputDescription> get_LeftShoulderViewRequest() { }

	[CompilerGenerated]
	public WeaponMagazineModel get_Magazine() { }

	[CompilerGenerated]
	public CharacterMainMenuExitModel get_MainMenuExitModel() { }

	[CompilerGenerated]
	public IEventModel get_MeleeAttackEvent() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_MovementInertiaDisabledByCheat() { }

	[CompilerGenerated]
	public MoveSpeedModel get_MoveSpeedModel() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_NonLethalHitTs() { }

	[CompilerGenerated]
	public IPrimitiveModel<PlayerLeaveBattleReasonDescription> get_PlayerLeaveBattleReasonModel() { }

	[CompilerGenerated]
	public IPocketsModel get_Pockets() { }

	[CompilerGenerated]
	public RequestModel<ValueTuple`3<ProlongedInteractionInputDescription, MutuallyExclusiveProcessesDescription, Int32>> get_ProlongedInteractionRequest() { }

	[CompilerGenerated]
	public RequestModel<Int32> get_PutCargoInInventoryRequest() { }

	[CompilerGenerated]
	public QuickSlotsModel get_QuickSlots() { }

	[CompilerGenerated]
	public RandomModel get_Random() { }

	[CompilerGenerated]
	public IntentionModel get_ReloadIntention() { }

	[CompilerGenerated]
	public ReloadParamsModel get_ReloadParamsModel() { }

	[CompilerGenerated]
	public RequestModel<PlayerRoleDescription> get_RemoveRequest() { }

	[CompilerGenerated]
	public RequestModel<ValueTuple`4<OutbuildingSlotDescription, FirstAidCabinetSlotDescription, CopPresetDescription, Boolean>> get_RespawnRequest() { }

	[CompilerGenerated]
	public SelectedQuickSlotModel get_SelectedQuickSlot() { }

	[CompilerGenerated]
	public IEventModel get_SelectNotEmptyQuickSlotEvent() { }

	[CompilerGenerated]
	public RequestModel<QuickSlotDescription> get_SelectQuickSlotRequest() { }

	[CompilerGenerated]
	public IEventModel get_ShotEvent() { }

	[CompilerGenerated]
	public IEventModel get_ShotInput() { }

	[CompilerGenerated]
	public SprintModel get_SprintModel() { }

	[CompilerGenerated]
	public RequestModel<SprintInputDescription> get_SprintRequest() { }

	[CompilerGenerated]
	public BattleCharacterStaminaModel get_Stamina() { }

	[CompilerGenerated]
	public BattleCharacterStaminaDamageModel get_StaminaDamage() { }

	[CompilerGenerated]
	public IEventModel get_SuicideEvent() { }

	[CompilerGenerated]
	public IEventModel get_SurrenderCommandEvent() { }

	[CompilerGenerated]
	public SurrenderModel get_SurrenderModel() { }

	[CompilerGenerated]
	public RequestModel<SurrenderInputDescription> get_SurrenderRequest() { }

	[CompilerGenerated]
	public TakeInHandsIntentionOnEquipDelayEndsModel get_TakeInHandsIntentionOnEquipDelayEnds() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_TargetAiming() { }

	[CompilerGenerated]
	public RequestModel<LocationHideObjectDescription> get_TeleportIntoHideObject() { }

	[CompilerGenerated]
	public RequestModel<Unit> get_TeleportOutOfHideObject() { }

	[CompilerGenerated]
	public RequestModel<ValueTuple`2<Vector3, Vector3>> get_TeleportRequest() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_TeleportTs() { }

	[CompilerGenerated]
	public ThrowableItemCooldownModel get_ThrowableItemCooldownModel() { }

	[CompilerGenerated]
	public RequestModel<ValueTuple`3<GrenadeDescription, Vector3, Vector3>> get_ThrowGrenadeRequest() { }

	[CompilerGenerated]
	public ITimeEffectsModel get_TimeEffectsModel() { }

	[CompilerGenerated]
	public UsableItemCooldownModel get_UsableItemCooldownModel() { }

	[CompilerGenerated]
	public RequestModel<ValueTuple`2<UseEntityCommandDescription, Int32>> get_UseEntityRequest() { }

	[CompilerGenerated]
	public VehicleLeaveModel get_VehicleLeave() { }

	[CompilerGenerated]
	public VelocityDamageModel get_VelocityDamage() { }

	[CompilerGenerated]
	public IEventModel get_WarpedEvent() { }

	[CompilerGenerated]
	public IEventModel get_WeaponReloadEvent() { }

	[CompilerGenerated]
	public IPrimitiveModel<Single> get_WeaponSpread() { }

	[CompilerGenerated]
	public WeaponSpreadArgsModel get_WeaponSpreadArgsModel() { }

}

