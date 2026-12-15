namespace Models.Data;

public class BattleCharacterCommonData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<PlayerRoleDescription> <Role>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Vector3> <Position>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Vector3> <LookDirection>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <Rx>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <Ry>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <Rz>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <TurningStartTs>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <TurningToLeft>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <TurningOriginalYaw>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsFiring>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ShotEndTs>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly IPrimitiveData<CharacterControllerStateDescription> <CharacterControllerState>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly IPrimitiveData<Byte> <GroundSurfaceType>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsSprinting>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly IPrimitiveData<WeaponReloadStateDescription> <ReloadState>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ReloadEndTs>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsBackgroundReload>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsCrouching>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <CrouchTransitionEndTs>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly IPrimitiveData<InventoryItemDescription> <ItemInHands>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <QuickSlotSelectTs>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly IPrimitiveData<ItemActionTypeDescription> <ItemActionType>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <ItemActionCastProcess>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ItemActionProcessEndTs>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsDead>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <WeaponClickTickIndex>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <VehicleEntityId>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly IPrimitiveData<VehicleSeatSlotDescription> <VehicleSeatSlot>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly IPrimitiveData<BattleStanceDescription> <BattleStance>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsArmed>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly CustomizationData <Customization>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CustomizationVersion>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <SurrenderTs>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <SurrenderCommandTs>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ArrestTs>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly IPrimitiveData<ArrestStateDescription> <ArrestState>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <UncuffBySomeoneTs>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ThreatenTs>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <MeleeAttackHitTs>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <KnockoutEndTs>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly IPrimitiveData<KnockoutPhaseDescription> <KnockoutPhase>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <KnockoutHitDirectionSectorIndex>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ReviveEndTs>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <BreakColliderHitTs>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private readonly IPrimitiveData<CopCustomizeDescription> <CopCustomize>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <KnockdownEndTs>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsKnockedForward>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <EmotionEndTs>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private readonly IPrimitiveData<EmotionDescription> <Emotion>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ProlongedInteractionEntityId>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ProlongedInteractionEndTs>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private readonly IPrimitiveData<MutuallyExclusiveProcessesDescription> <MutuallyExclusiveProcess>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private readonly CargoData <Cargo>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private readonly IPrimitiveData<BlindedEffectDescription> <BlindedEffect>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private readonly IPrimitiveData<WeaponSkinDescription> <CurrentWeaponSkin>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private readonly IPrimitiveData<BattleCharacterAnimatorStateDescription> <AnimatorState>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private readonly IPrimitiveData<BlendTreeMotionTime> <AnimatorLastMotionTime>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <AnimatorNativeMotionTimeLastUpdateTs>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <AnimatorNativeMotionTimeDuration>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <AnimatorNativeMotionTimeValueQuantized>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <ImmuneEndTs>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsLeftShoulderView>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <HasMovementIntention>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <BribeCoinsAmount>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <TimeFalling>k__BackingField; //Field offset: 0x220

	public IPrimitiveData<BlendTreeMotionTime> AnimatorLastMotionTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> AnimatorNativeMotionTimeDuration
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> AnimatorNativeMotionTimeLastUpdateTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> AnimatorNativeMotionTimeValueQuantized
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<BattleCharacterAnimatorStateDescription> AnimatorState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<ArrestStateDescription> ArrestState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ArrestTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<BattleStanceDescription> BattleStance
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<BlindedEffectDescription> BlindedEffect
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> BreakColliderHitTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> BribeCoinsAmount
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CargoData Cargo
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<CharacterControllerStateDescription> CharacterControllerState
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<CopCustomizeDescription> CopCustomize
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> CrouchTransitionEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<WeaponSkinDescription> CurrentWeaponSkin
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CustomizationData Customization
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> CustomizationVersion
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<EmotionDescription> Emotion
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> EmotionEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Byte> GroundSurfaceType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> HasMovementIntention
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ImmuneEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsArmed
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsBackgroundReload
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsCrouching
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsDead
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsFiring
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsKnockedForward
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsLeftShoulderView
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> IsSprinting
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Boolean> ItemActionCastProcess
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ItemActionProcessEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<ItemActionTypeDescription> ItemActionType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<InventoryItemDescription> ItemInHands
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> KnockdownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> KnockoutEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> KnockoutHitDirectionSectorIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<KnockoutPhaseDescription> KnockoutPhase
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Vector3> LookDirection
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> MeleeAttackHitTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<MutuallyExclusiveProcessesDescription> MutuallyExclusiveProcess
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Vector3> Position
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> ProlongedInteractionEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> ProlongedInteractionEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> QuickSlotSelectTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ReloadEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<WeaponReloadStateDescription> ReloadState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ReviveEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<PlayerRoleDescription> Role
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Single> Rx
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Single> Ry
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Single> Rz
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> ShotEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> SurrenderCommandTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> SurrenderTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> ThreatenTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int64> TimeFalling
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Single> TurningOriginalYaw
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> TurningStartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> TurningToLeft
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> UncuffBySomeoneTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> VehicleEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<VehicleSeatSlotDescription> VehicleSeatSlot
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveData<Int32> WeaponClickTickIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterCommonData() { }

	[CompilerGenerated]
	public IPrimitiveData<BlendTreeMotionTime> get_AnimatorLastMotionTime() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_AnimatorNativeMotionTimeDuration() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_AnimatorNativeMotionTimeLastUpdateTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_AnimatorNativeMotionTimeValueQuantized() { }

	[CompilerGenerated]
	public IPrimitiveData<BattleCharacterAnimatorStateDescription> get_AnimatorState() { }

	[CompilerGenerated]
	public IPrimitiveData<ArrestStateDescription> get_ArrestState() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ArrestTs() { }

	[CompilerGenerated]
	public IPrimitiveData<BattleStanceDescription> get_BattleStance() { }

	[CompilerGenerated]
	public IPrimitiveData<BlindedEffectDescription> get_BlindedEffect() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_BreakColliderHitTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_BribeCoinsAmount() { }

	[CompilerGenerated]
	public CargoData get_Cargo() { }

	[CompilerGenerated]
	public IPrimitiveData<CharacterControllerStateDescription> get_CharacterControllerState() { }

	[CompilerGenerated]
	public IPrimitiveData<CopCustomizeDescription> get_CopCustomize() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_CrouchTransitionEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<WeaponSkinDescription> get_CurrentWeaponSkin() { }

	[CompilerGenerated]
	public CustomizationData get_Customization() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CustomizationVersion() { }

	[CompilerGenerated]
	public IPrimitiveData<EmotionDescription> get_Emotion() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_EmotionEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Byte> get_GroundSurfaceType() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_HasMovementIntention() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ImmuneEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsArmed() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsBackgroundReload() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsCrouching() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsDead() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsFiring() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsKnockedForward() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsLeftShoulderView() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsSprinting() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_ItemActionCastProcess() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ItemActionProcessEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<ItemActionTypeDescription> get_ItemActionType() { }

	[CompilerGenerated]
	public IPrimitiveData<InventoryItemDescription> get_ItemInHands() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_KnockdownEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_KnockoutEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_KnockoutHitDirectionSectorIndex() { }

	[CompilerGenerated]
	public IPrimitiveData<KnockoutPhaseDescription> get_KnockoutPhase() { }

	[CompilerGenerated]
	public IPrimitiveData<Vector3> get_LookDirection() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_MeleeAttackHitTs() { }

	[CompilerGenerated]
	public IPrimitiveData<MutuallyExclusiveProcessesDescription> get_MutuallyExclusiveProcess() { }

	[CompilerGenerated]
	public IPrimitiveData<Vector3> get_Position() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ProlongedInteractionEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ProlongedInteractionEntityId() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_QuickSlotSelectTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ReloadEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<WeaponReloadStateDescription> get_ReloadState() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ReviveEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<PlayerRoleDescription> get_Role() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_Rx() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_Ry() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_Rz() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ShotEndTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_SurrenderCommandTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_SurrenderTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_ThreatenTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_TimeFalling() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_TurningOriginalYaw() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_TurningStartTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_TurningToLeft() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_UncuffBySomeoneTs() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_VehicleEntityId() { }

	[CompilerGenerated]
	public IPrimitiveData<VehicleSeatSlotDescription> get_VehicleSeatSlot() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_WeaponClickTickIndex() { }

}

