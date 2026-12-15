namespace Models.Models.BattleCharacter;

public class BattleCharacterModel
{
	[CompilerGenerated]
	private readonly BattleCharacterPrivateModel <PrivateModel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly EventsModel <Events>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IEventModel <GroundedEvent>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IEventModel <SwimmingStartEvent>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IEventModel <EnteredDeepWaterEvent>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly BattleCharacterData <Data>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly BattleCharacterConfig <Config>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly BodyIdModel <BodyIdModel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly ITransformModel <Transform>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly CharacterReplicatedTransformModel <ReplicatedTransform>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly LastPositionModel <LastPositionModel>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly LookDirectionModel <LookDirection>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly ReplicatedLookDirectionModel <ReplicatedLookDirection>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly TurningModel <TurningModel>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly LastLookDirectionModel <LastLookDirection>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly InputsModel <InputsModel>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly InputModel <Input>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly InputModel <LastInput>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly VectorInputModel <MoveInput>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly LookDirectionInputModel <LookDirectionInput>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly CharacterVelocityModel <Velocity>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly FireModel <FireModel>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly IPrimitiveModel<CharacterControllerStateDescription> <CharacterControllerState>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly CharacterControllerGroundModel <CharacterControllerGroundModel>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly GroundConstraintsModel <GroundConstraintsModel>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly WaterConstraintsModel <WaterConstraintsModel>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly CharacterControllerWaterModel <CharacterControllerWaterModel>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsDead>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly ShotArgsModel <ShotArgsModel>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly ShotResultModel <ShotResultModel>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly ShotInterpolationModel <ShotInterpolationModel>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly DamageImmuneModel <DamageImmuneModel>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly IMoveDirectionModel <MoveDirectionModel>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly IHitBoxAccessModel <HitBoxAccess>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private readonly HitBoxIdModel <HitBoxId>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly SkeletonAnimationModel <SkeletonAnimationModel>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private readonly SkeletonModel <SkeletonModel>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	private readonly BattleCharacterAnimatorModel <Animator>k__BackingField; //Field offset: 0x140
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsSprintingModel>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private readonly IWeaponModel <Weapon>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	private readonly WeaponReloadModel <WeaponReload>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	private readonly CrouchModel <CrouchModel>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private readonly QuickSlotSelectProgressModel <QuickSlotSelectProgress>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	private readonly ItemInHandsModel <ItemInHandsModel>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	private readonly CharacterExitModel <ExitModel>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	private readonly CharacterSpeedModel <CharacterSpeedModel>k__BackingField; //Field offset: 0x180
	[CompilerGenerated]
	private readonly ItemActionProcessModel <ItemActionProcess>k__BackingField; //Field offset: 0x188
	[CompilerGenerated]
	private readonly ThrowItemModel <ThrowItem>k__BackingField; //Field offset: 0x190
	[CompilerGenerated]
	private readonly IEventsSet<BattleCharacterContactEventData> <PhysicsContactEvents>k__BackingField; //Field offset: 0x198
	[CompilerGenerated]
	private readonly UsableItemModel <UsableItemModel>k__BackingField; //Field offset: 0x1A0
	[CompilerGenerated]
	private readonly ThrowableItemModel <ThrowableItemModel>k__BackingField; //Field offset: 0x1A8
	[CompilerGenerated]
	private readonly EnterLeaveVehicleRequestModel <EnterLeaveVehicleRequestModel>k__BackingField; //Field offset: 0x1B0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HasArmor>k__BackingField; //Field offset: 0x1B8
	[CompilerGenerated]
	private readonly IPrimitiveModel<String> <Nickname>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <WeaponClickTickIndex>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private readonly InVehicleModel <InVehicleModel>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private readonly BattleCharacterCarInputModel <CarInput>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private readonly BattleCharacterHelicopterInputModel <HelicopterInput>k__BackingField; //Field offset: 0x1E0
	[CompilerGenerated]
	private readonly IBattleCharacterStateModel <StateModel>k__BackingField; //Field offset: 0x1E8
	[CompilerGenerated]
	private readonly IRigidBodyEnabledModel <RigidBodyEnabled>k__BackingField; //Field offset: 0x1F0
	[CompilerGenerated]
	private readonly BattleStanceModel <BattleStanceModel>k__BackingField; //Field offset: 0x1F8
	[CompilerGenerated]
	private readonly ArmedModel <ArmedModel>k__BackingField; //Field offset: 0x200
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsBackgroundReload>k__BackingField; //Field offset: 0x208
	[CompilerGenerated]
	private readonly IPrimitiveModel<PlayerRoleDescription> <Role>k__BackingField; //Field offset: 0x210
	[CompilerGenerated]
	private readonly RestoreHealthModel <RestoreHealthModel>k__BackingField; //Field offset: 0x218
	[CompilerGenerated]
	private readonly ChangeRoleTickIndexModel <ChangeRoleTickIndexModel>k__BackingField; //Field offset: 0x220
	[CompilerGenerated]
	private readonly DeserterModel <DeserterModel>k__BackingField; //Field offset: 0x228
	[CompilerGenerated]
	private readonly DesiredYawModel <DesiredYawModel>k__BackingField; //Field offset: 0x230
	[CompilerGenerated]
	private readonly ICustomizationModel <CustomizationModel>k__BackingField; //Field offset: 0x238
	[CompilerGenerated]
	private readonly ICustomizationVersionModel <CustomizationVersionModel>k__BackingField; //Field offset: 0x240
	[CompilerGenerated]
	private readonly EntityAoiModel <AoiModel>k__BackingField; //Field offset: 0x248
	[CompilerGenerated]
	private readonly SurrenderCommandModel <SurrenderCommandModel>k__BackingField; //Field offset: 0x250
	[CompilerGenerated]
	private readonly ArrestTargetModel <ArrestTargetModel>k__BackingField; //Field offset: 0x258
	[CompilerGenerated]
	private readonly PlayerBattleModel <PlayerBattleModel>k__BackingField; //Field offset: 0x260
	[CompilerGenerated]
	private readonly BecomeRobberModel <BecomeRobberModel>k__BackingField; //Field offset: 0x268
	[CompilerGenerated]
	private readonly RobberInventoryCostModel <RobberInventoryCostModel>k__BackingField; //Field offset: 0x270
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <ThreatenTs>k__BackingField; //Field offset: 0x278
	[CompilerGenerated]
	private readonly BattleCharacterLootNotificationModel <LootNotification>k__BackingField; //Field offset: 0x280
	[CompilerGenerated]
	private readonly IShotDebugInfoModel <ShotDebugInfoModel>k__BackingField; //Field offset: 0x288
	[CompilerGenerated]
	private readonly MeleeAttackModel <MeleeAttackModel>k__BackingField; //Field offset: 0x290
	[CompilerGenerated]
	private readonly IPositionModel <CenterPosition>k__BackingField; //Field offset: 0x298
	[CompilerGenerated]
	private readonly KnockoutModel <KnockoutModel>k__BackingField; //Field offset: 0x2A0
	[CompilerGenerated]
	private readonly RevivalModel <RevivalModel>k__BackingField; //Field offset: 0x2A8
	[CompilerGenerated]
	private readonly SubscribeEntitiesModel <SubscribeEntities>k__BackingField; //Field offset: 0x2B0
	[CompilerGenerated]
	private readonly RoleTimeModel <RoleTimeModel>k__BackingField; //Field offset: 0x2B8
	[CompilerGenerated]
	private readonly IClientNotificationsCollection <ClientNotifications>k__BackingField; //Field offset: 0x2C0
	[CompilerGenerated]
	private readonly BreakColliderModel <BreakColliderModel>k__BackingField; //Field offset: 0x2C8
	[CompilerGenerated]
	private readonly CopCustomizeModel <CopCustomizeModel>k__BackingField; //Field offset: 0x2D0
	[CompilerGenerated]
	private readonly KnockdownModel <KnockdownModel>k__BackingField; //Field offset: 0x2D8
	[CompilerGenerated]
	private readonly KnockdownLeaveStateModel <KnockdownLeaveStateModel>k__BackingField; //Field offset: 0x2E0
	[CompilerGenerated]
	private readonly EmotionModel <EmotionModel>k__BackingField; //Field offset: 0x2E8
	[CompilerGenerated]
	private readonly CharacterCargoModel <CargoModel>k__BackingField; //Field offset: 0x2F0
	[CompilerGenerated]
	private readonly CharacterValidationModel <ValidationModel>k__BackingField; //Field offset: 0x2F8
	[CompilerGenerated]
	private readonly IPrimitiveModel<BlindedEffectDescription> <BlindedEffectModel>k__BackingField; //Field offset: 0x300
	[CompilerGenerated]
	private readonly YawTowardsWorldObjectsModel <YawTowardsWorldObjectsModel>k__BackingField; //Field offset: 0x308
	[CompilerGenerated]
	private readonly IPrimitiveModel<WeaponSkinDescription> <CurrentWeaponSkin>k__BackingField; //Field offset: 0x310
	[CompilerGenerated]
	private readonly SurrenderStateModel <SurrenderStateModel>k__BackingField; //Field offset: 0x318
	[CompilerGenerated]
	private readonly ICapsuleColliderParamsModel <CapsuleColliderParams>k__BackingField; //Field offset: 0x320
	[CompilerGenerated]
	private readonly CharacterImmuneStateModel <ImmuneStateModel>k__BackingField; //Field offset: 0x328
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsLeftShoulderView>k__BackingField; //Field offset: 0x330
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HasMovementIntention>k__BackingField; //Field offset: 0x338
	[CompilerGenerated]
	private readonly BribeModel <BribeModel>k__BackingField; //Field offset: 0x340
	[CompilerGenerated]
	private readonly ProlongedInteractionModel <ProlongedInteractionModel>k__BackingField; //Field offset: 0x348
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <TimeFalling>k__BackingField; //Field offset: 0x350

	public BattleCharacterAnimatorModel Animator
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public EntityAoiModel AoiModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ArmedModel ArmedModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ArrestTargetModel ArrestTargetModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleStanceModel BattleStanceModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BecomeRobberModel BecomeRobberModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<BlindedEffectDescription> BlindedEffectModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PhysicsBodyId BodyId
	{
		 get { } //Length: 27
	}

	public BodyIdModel BodyIdModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreakColliderModel BreakColliderModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BribeModel BribeModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ICapsuleColliderParamsModel CapsuleColliderParams
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterCargoModel CargoModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterCarInputModel CarInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPositionModel CenterPosition
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ChangeRoleTickIndexModel ChangeRoleTickIndexModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterControllerGroundModel CharacterControllerGroundModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<CharacterControllerStateDescription> CharacterControllerState
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterControllerWaterModel CharacterControllerWaterModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterSpeedModel CharacterSpeedModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IClientNotificationsCollection ClientNotifications
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterConfig Config
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CopCustomizeModel CopCustomizeModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CrouchModel CrouchModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<WeaponSkinDescription> CurrentWeaponSkin
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ICustomizationModel CustomizationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ICustomizationVersionModel CustomizationVersionModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DamageImmuneModel DamageImmuneModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterData Data
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DeserterModel DeserterModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DesiredYawModel DesiredYawModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public EmotionModel EmotionModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventModel EnteredDeepWaterEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EnterLeaveVehicleRequestModel EnterLeaveVehicleRequestModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public EventsModel Events
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterExitModel ExitModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public FireModel FireModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public GroundConstraintsModel GroundConstraintsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventModel GroundedEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Boolean> HasArmor
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> HasMovementIntention
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterHelicopterInputModel HelicopterInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IHitBoxAccessModel HitBoxAccess
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public HitBoxIdModel HitBoxId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public CharacterImmuneStateModel ImmuneStateModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel Input
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputsModel InputsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InVehicleModel InVehicleModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsBackgroundReload
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsDead
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsLeftShoulderView
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Boolean> IsSprintingModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ItemActionProcessModel ItemActionProcess
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ItemInHandsModel ItemInHandsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public KnockdownLeaveStateModel KnockdownLeaveStateModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public KnockdownModel KnockdownModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public KnockoutModel KnockoutModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public InputModel LastInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LastLookDirectionModel LastLookDirection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public LastPositionModel LastPositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LookDirectionModel LookDirection
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LookDirectionInputModel LookDirectionInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterLootNotificationModel LootNotification
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MeleeAttackModel MeleeAttackModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IMoveDirectionModel MoveDirectionModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public VectorInputModel MoveInput
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<String> Nickname
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventsSet<BattleCharacterContactEventData> PhysicsContactEvents
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public PlayerBattleModel PlayerBattleModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterPrivateModel PrivateModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ProlongedInteractionModel ProlongedInteractionModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public QuickSlotSelectProgressModel QuickSlotSelectProgress
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReplicatedLookDirectionModel ReplicatedLookDirection
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterReplicatedTransformModel ReplicatedTransform
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RestoreHealthModel RestoreHealthModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RevivalModel RevivalModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IRigidBodyEnabledModel RigidBodyEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RobberInventoryCostModel RobberInventoryCostModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<PlayerRoleDescription> Role
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RoleTimeModel RoleTimeModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ShotArgsModel ShotArgsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IShotDebugInfoModel ShotDebugInfoModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ShotInterpolationModel ShotInterpolationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ShotResultModel ShotResultModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SkeletonAnimationModel SkeletonAnimationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SkeletonModel SkeletonModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IBattleCharacterStateModel StateModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SubscribeEntitiesModel SubscribeEntities
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SurrenderCommandModel SurrenderCommandModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SurrenderStateModel SurrenderStateModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IEventModel SwimmingStartEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int64> ThreatenTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ThrowableItemModel ThrowableItemModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ThrowItemModel ThrowItem
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int64> TimeFalling
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ITransformModel Transform
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TurningModel TurningModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public UsableItemModel UsableItemModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterValidationModel ValidationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterVelocityModel Velocity
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WaterConstraintsModel WaterConstraintsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IWeaponModel Weapon
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IPrimitiveModel<Int32> WeaponClickTickIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public WeaponReloadModel WeaponReload
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public YawTowardsWorldObjectsModel YawTowardsWorldObjectsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterModel(int id, BattleCharacterConfig config, BattleCharacterData data, PlayerBattleModel playerBattleModel, IReplicationGridLayers replicationGridLayers) { }

	[CompilerGenerated]
	public BattleCharacterAnimatorModel get_Animator() { }

	[CompilerGenerated]
	public EntityAoiModel get_AoiModel() { }

	[CompilerGenerated]
	public ArmedModel get_ArmedModel() { }

	[CompilerGenerated]
	public ArrestTargetModel get_ArrestTargetModel() { }

	[CompilerGenerated]
	public BattleStanceModel get_BattleStanceModel() { }

	[CompilerGenerated]
	public BecomeRobberModel get_BecomeRobberModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<BlindedEffectDescription> get_BlindedEffectModel() { }

	public PhysicsBodyId get_BodyId() { }

	[CompilerGenerated]
	public BodyIdModel get_BodyIdModel() { }

	[CompilerGenerated]
	public BreakColliderModel get_BreakColliderModel() { }

	[CompilerGenerated]
	public BribeModel get_BribeModel() { }

	[CompilerGenerated]
	public ICapsuleColliderParamsModel get_CapsuleColliderParams() { }

	[CompilerGenerated]
	public CharacterCargoModel get_CargoModel() { }

	[CompilerGenerated]
	public BattleCharacterCarInputModel get_CarInput() { }

	[CompilerGenerated]
	public IPositionModel get_CenterPosition() { }

	[CompilerGenerated]
	public ChangeRoleTickIndexModel get_ChangeRoleTickIndexModel() { }

	[CompilerGenerated]
	public CharacterControllerGroundModel get_CharacterControllerGroundModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<CharacterControllerStateDescription> get_CharacterControllerState() { }

	[CompilerGenerated]
	public CharacterControllerWaterModel get_CharacterControllerWaterModel() { }

	[CompilerGenerated]
	public CharacterSpeedModel get_CharacterSpeedModel() { }

	[CompilerGenerated]
	public IClientNotificationsCollection get_ClientNotifications() { }

	[CompilerGenerated]
	public BattleCharacterConfig get_Config() { }

	[CompilerGenerated]
	public CopCustomizeModel get_CopCustomizeModel() { }

	[CompilerGenerated]
	public CrouchModel get_CrouchModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<WeaponSkinDescription> get_CurrentWeaponSkin() { }

	[CompilerGenerated]
	public ICustomizationModel get_CustomizationModel() { }

	[CompilerGenerated]
	public ICustomizationVersionModel get_CustomizationVersionModel() { }

	[CompilerGenerated]
	public DamageImmuneModel get_DamageImmuneModel() { }

	[CompilerGenerated]
	public BattleCharacterData get_Data() { }

	[CompilerGenerated]
	public DeserterModel get_DeserterModel() { }

	[CompilerGenerated]
	public DesiredYawModel get_DesiredYawModel() { }

	[CompilerGenerated]
	public EmotionModel get_EmotionModel() { }

	[CompilerGenerated]
	public IEventModel get_EnteredDeepWaterEvent() { }

	[CompilerGenerated]
	public EnterLeaveVehicleRequestModel get_EnterLeaveVehicleRequestModel() { }

	[CompilerGenerated]
	public EventsModel get_Events() { }

	[CompilerGenerated]
	public CharacterExitModel get_ExitModel() { }

	[CompilerGenerated]
	public FireModel get_FireModel() { }

	[CompilerGenerated]
	public GroundConstraintsModel get_GroundConstraintsModel() { }

	[CompilerGenerated]
	public IEventModel get_GroundedEvent() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_HasArmor() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_HasMovementIntention() { }

	[CompilerGenerated]
	public BattleCharacterHelicopterInputModel get_HelicopterInput() { }

	[CompilerGenerated]
	public IHitBoxAccessModel get_HitBoxAccess() { }

	[CompilerGenerated]
	public HitBoxIdModel get_HitBoxId() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public CharacterImmuneStateModel get_ImmuneStateModel() { }

	[CompilerGenerated]
	public InputModel get_Input() { }

	[CompilerGenerated]
	public InputsModel get_InputsModel() { }

	[CompilerGenerated]
	public InVehicleModel get_InVehicleModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsBackgroundReload() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsDead() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsLeftShoulderView() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsSprintingModel() { }

	[CompilerGenerated]
	public ItemActionProcessModel get_ItemActionProcess() { }

	[CompilerGenerated]
	public ItemInHandsModel get_ItemInHandsModel() { }

	[CompilerGenerated]
	public KnockdownLeaveStateModel get_KnockdownLeaveStateModel() { }

	[CompilerGenerated]
	public KnockdownModel get_KnockdownModel() { }

	[CompilerGenerated]
	public KnockoutModel get_KnockoutModel() { }

	[CompilerGenerated]
	public InputModel get_LastInput() { }

	[CompilerGenerated]
	public LastLookDirectionModel get_LastLookDirection() { }

	[CompilerGenerated]
	public LastPositionModel get_LastPositionModel() { }

	[CompilerGenerated]
	public LookDirectionModel get_LookDirection() { }

	[CompilerGenerated]
	public LookDirectionInputModel get_LookDirectionInput() { }

	[CompilerGenerated]
	public BattleCharacterLootNotificationModel get_LootNotification() { }

	[CompilerGenerated]
	public MeleeAttackModel get_MeleeAttackModel() { }

	[CompilerGenerated]
	public IMoveDirectionModel get_MoveDirectionModel() { }

	[CompilerGenerated]
	public VectorInputModel get_MoveInput() { }

	[CompilerGenerated]
	public IPrimitiveModel<String> get_Nickname() { }

	[CompilerGenerated]
	public IEventsSet<BattleCharacterContactEventData> get_PhysicsContactEvents() { }

	[CompilerGenerated]
	public PlayerBattleModel get_PlayerBattleModel() { }

	[CompilerGenerated]
	public BattleCharacterPrivateModel get_PrivateModel() { }

	[CompilerGenerated]
	public ProlongedInteractionModel get_ProlongedInteractionModel() { }

	[CompilerGenerated]
	public QuickSlotSelectProgressModel get_QuickSlotSelectProgress() { }

	[CompilerGenerated]
	public ReplicatedLookDirectionModel get_ReplicatedLookDirection() { }

	[CompilerGenerated]
	public CharacterReplicatedTransformModel get_ReplicatedTransform() { }

	[CompilerGenerated]
	public RestoreHealthModel get_RestoreHealthModel() { }

	[CompilerGenerated]
	public RevivalModel get_RevivalModel() { }

	[CompilerGenerated]
	public IRigidBodyEnabledModel get_RigidBodyEnabled() { }

	[CompilerGenerated]
	public RobberInventoryCostModel get_RobberInventoryCostModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<PlayerRoleDescription> get_Role() { }

	[CompilerGenerated]
	public RoleTimeModel get_RoleTimeModel() { }

	[CompilerGenerated]
	public ShotArgsModel get_ShotArgsModel() { }

	[CompilerGenerated]
	public IShotDebugInfoModel get_ShotDebugInfoModel() { }

	[CompilerGenerated]
	public ShotInterpolationModel get_ShotInterpolationModel() { }

	[CompilerGenerated]
	public ShotResultModel get_ShotResultModel() { }

	[CompilerGenerated]
	public SkeletonAnimationModel get_SkeletonAnimationModel() { }

	[CompilerGenerated]
	public SkeletonModel get_SkeletonModel() { }

	[CompilerGenerated]
	public IBattleCharacterStateModel get_StateModel() { }

	[CompilerGenerated]
	public SubscribeEntitiesModel get_SubscribeEntities() { }

	[CompilerGenerated]
	public SurrenderCommandModel get_SurrenderCommandModel() { }

	[CompilerGenerated]
	public SurrenderStateModel get_SurrenderStateModel() { }

	[CompilerGenerated]
	public IEventModel get_SwimmingStartEvent() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_ThreatenTs() { }

	[CompilerGenerated]
	public ThrowableItemModel get_ThrowableItemModel() { }

	[CompilerGenerated]
	public ThrowItemModel get_ThrowItem() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_TimeFalling() { }

	[CompilerGenerated]
	public ITransformModel get_Transform() { }

	[CompilerGenerated]
	public TurningModel get_TurningModel() { }

	[CompilerGenerated]
	public UsableItemModel get_UsableItemModel() { }

	[CompilerGenerated]
	public CharacterValidationModel get_ValidationModel() { }

	[CompilerGenerated]
	public CharacterVelocityModel get_Velocity() { }

	[CompilerGenerated]
	public WaterConstraintsModel get_WaterConstraintsModel() { }

	[CompilerGenerated]
	public IWeaponModel get_Weapon() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_WeaponClickTickIndex() { }

	[CompilerGenerated]
	public WeaponReloadModel get_WeaponReload() { }

	[CompilerGenerated]
	public YawTowardsWorldObjectsModel get_YawTowardsWorldObjectsModel() { }

}

