namespace Game.Battle.EntityModel.BattleCharacter.Views;

public class BattleCharacterEntityView : MonoBehaviour, IComponentContent
{
	[CompilerGenerated]
	[SerializeField]
	private CharacterMovementView <MovementView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CharacterAnimationView <AnimationView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CharacterWithWeaponAnimationView <WithWeaponAnimationView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private DebugLookDirectionView <DebugLookDirectionView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private DebugShotPositionView <DebugShotPositionView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Transform <WeaponParent>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Transform <UsableItemParent>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private Transform <FollowCamera>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Transform <FollowCameraCloseToGround>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Transform <FollowCameraKnockout>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Transform <FollowCameraVehicle>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private Transform <FollowCameraVehicleSpring>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private Transform <LookRotation>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private Transform <PlayerWeaponParent>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private Transform <SetWeaponParent>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private Transform <GlassBreakerParent>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private PlayerWeaponAnimationView <PlayerWeaponAnimationView>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private Transform <AfakSuppliesParent>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private RendersVisibleView <RendersVisibleView>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private CharacterCustomizationView <CustomizationView>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private BattleCharacterCustomizationView <BattleCustomizationView>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private LightProbeReceiver <LightProbeReceiver>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private HidingInteractionView <HidingInteractionView>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private CapsuleCollider <TargetCollider>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	private Transform <HeadPosition>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private HandcuffEventView <HandcuffEventView>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	private SpineAdaptationManualBehavior <SpineAdaptationManualBehavior>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[SerializeField]
	private HeadAdaptationManualBehavior <NeckAdaptationManualBehavior>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[SerializeField]
	private HeadAdaptationManualBehavior <HeadAdaptationManualBehavior>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	[SerializeField]
	private DroppedItemAnimationHelperManualBehavior <DroppedItemAnimationHelperManualBehavior>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[SerializeField]
	private Transform <CargoParentRight>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[SerializeField]
	private Transform <CargoParentLeft>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<BodyPose> <BodyPoseStateGroup>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	[SerializeField]
	private SoakingBoundsView <WetnessBoundsView>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	[SerializeField]
	private BattleAssistanceTargetView <BattleAssistanceView>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[SerializeField]
	private ParticleSystem <WaterEffectsParticleSystem>k__BackingField; //Field offset: 0x140
	[SerializeField]
	private MonoBehaviour[] _disposables; //Field offset: 0x148
	[CompilerGenerated]
	[Header("Sound")]
	[SerializeField]
	private GameObject <SoundEmitter>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	[SerializeField]
	private GameObject <FootstepSoundEmitter>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	[SerializeField]
	private AkGameObj <SoundEmitterAkObject>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	[SerializeField]
	private AkRoomAwareObject <RoomVisitor>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	[SerializeField]
	private CashZoneSoundView <CashZoneSoundView>k__BackingField; //Field offset: 0x170
	[CompilerGenerated]
	[SerializeField]
	[Space]
	private CharacterFootstepsEventView <FootstepsEventView>k__BackingField; //Field offset: 0x178
	[CompilerGenerated]
	[SerializeField]
	private FootstepWhenTurningEventView <FootstepWhenTurningEventView>k__BackingField; //Field offset: 0x180

	public private Transform AfakSuppliesParent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CharacterAnimationView AnimationView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BattleAssistanceTargetView BattleAssistanceView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private BattleCharacterCustomizationView BattleCustomizationView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<BodyPose> BodyPoseStateGroup
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform CargoParentLeft
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform CargoParentRight
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CashZoneSoundView CashZoneSoundView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CharacterCustomizationView CustomizationView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private DebugLookDirectionView DebugLookDirectionView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private DebugShotPositionView DebugShotPositionView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private DroppedItemAnimationHelperManualBehavior DroppedItemAnimationHelperManualBehavior
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform FollowCamera
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform FollowCameraCloseToGround
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform FollowCameraKnockout
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform FollowCameraVehicle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform FollowCameraVehicleSpring
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CharacterFootstepsEventView FootstepsEventView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private GameObject FootstepSoundEmitter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private FootstepWhenTurningEventView FootstepWhenTurningEventView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform GlassBreakerParent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private HandcuffEventView HandcuffEventView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private HeadAdaptationManualBehavior HeadAdaptationManualBehavior
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform HeadPosition
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private HidingInteractionView HidingInteractionView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LightProbeReceiver LightProbeReceiver
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform LookRotation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private CharacterMovementView MovementView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private HeadAdaptationManualBehavior NeckAdaptationManualBehavior
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private PlayerWeaponAnimationView PlayerWeaponAnimationView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform PlayerWeaponParent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private RendersVisibleView RendersVisibleView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private AkRoomAwareObject RoomVisitor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform SetWeaponParent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private GameObject SoundEmitter
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private AkGameObj SoundEmitterAkObject
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SpineAdaptationManualBehavior SpineAdaptationManualBehavior
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CapsuleCollider TargetCollider
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform UsableItemParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ParticleSystem WaterEffectsParticleSystem
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform WeaponParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SoakingBoundsView WetnessBoundsView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CharacterWithWeaponAnimationView WithWeaponAnimationView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BattleCharacterEntityView() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	[CompilerGenerated]
	public Transform get_AfakSuppliesParent() { }

	[CompilerGenerated]
	public CharacterAnimationView get_AnimationView() { }

	[CompilerGenerated]
	public BattleAssistanceTargetView get_BattleAssistanceView() { }

	[CompilerGenerated]
	public BattleCharacterCustomizationView get_BattleCustomizationView() { }

	[CompilerGenerated]
	public EnumStateElement<BodyPose> get_BodyPoseStateGroup() { }

	[CompilerGenerated]
	public Transform get_CargoParentLeft() { }

	[CompilerGenerated]
	public Transform get_CargoParentRight() { }

	[CompilerGenerated]
	public CashZoneSoundView get_CashZoneSoundView() { }

	[CompilerGenerated]
	public CharacterCustomizationView get_CustomizationView() { }

	[CompilerGenerated]
	public DebugLookDirectionView get_DebugLookDirectionView() { }

	[CompilerGenerated]
	public DebugShotPositionView get_DebugShotPositionView() { }

	[CompilerGenerated]
	public DroppedItemAnimationHelperManualBehavior get_DroppedItemAnimationHelperManualBehavior() { }

	[CompilerGenerated]
	public Transform get_FollowCamera() { }

	[CompilerGenerated]
	public Transform get_FollowCameraCloseToGround() { }

	[CompilerGenerated]
	public Transform get_FollowCameraKnockout() { }

	[CompilerGenerated]
	public Transform get_FollowCameraVehicle() { }

	[CompilerGenerated]
	public Transform get_FollowCameraVehicleSpring() { }

	[CompilerGenerated]
	public CharacterFootstepsEventView get_FootstepsEventView() { }

	[CompilerGenerated]
	public GameObject get_FootstepSoundEmitter() { }

	[CompilerGenerated]
	public FootstepWhenTurningEventView get_FootstepWhenTurningEventView() { }

	[CompilerGenerated]
	public Transform get_GlassBreakerParent() { }

	[CompilerGenerated]
	public HandcuffEventView get_HandcuffEventView() { }

	[CompilerGenerated]
	public HeadAdaptationManualBehavior get_HeadAdaptationManualBehavior() { }

	[CompilerGenerated]
	public Transform get_HeadPosition() { }

	[CompilerGenerated]
	public HidingInteractionView get_HidingInteractionView() { }

	[CompilerGenerated]
	public LightProbeReceiver get_LightProbeReceiver() { }

	[CompilerGenerated]
	public Transform get_LookRotation() { }

	[CompilerGenerated]
	public CharacterMovementView get_MovementView() { }

	[CompilerGenerated]
	public HeadAdaptationManualBehavior get_NeckAdaptationManualBehavior() { }

	[CompilerGenerated]
	public PlayerWeaponAnimationView get_PlayerWeaponAnimationView() { }

	[CompilerGenerated]
	public Transform get_PlayerWeaponParent() { }

	[CompilerGenerated]
	public RendersVisibleView get_RendersVisibleView() { }

	[CompilerGenerated]
	public AkRoomAwareObject get_RoomVisitor() { }

	[CompilerGenerated]
	public Transform get_SetWeaponParent() { }

	[CompilerGenerated]
	public GameObject get_SoundEmitter() { }

	[CompilerGenerated]
	public AkGameObj get_SoundEmitterAkObject() { }

	[CompilerGenerated]
	public SpineAdaptationManualBehavior get_SpineAdaptationManualBehavior() { }

	[CompilerGenerated]
	public CapsuleCollider get_TargetCollider() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	public Transform get_UsableItemParent() { }

	[CompilerGenerated]
	public ParticleSystem get_WaterEffectsParticleSystem() { }

	[CompilerGenerated]
	public Transform get_WeaponParent() { }

	[CompilerGenerated]
	public SoakingBoundsView get_WetnessBoundsView() { }

	[CompilerGenerated]
	public CharacterWithWeaponAnimationView get_WithWeaponAnimationView() { }

	private void IKUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void set_AfakSuppliesParent(Transform value) { }

	[CompilerGenerated]
	private void set_AnimationView(CharacterAnimationView value) { }

	[CompilerGenerated]
	private void set_BattleAssistanceView(BattleAssistanceTargetView value) { }

	[CompilerGenerated]
	private void set_BattleCustomizationView(BattleCharacterCustomizationView value) { }

	[CompilerGenerated]
	private void set_BodyPoseStateGroup(EnumStateElement<BodyPose> value) { }

	[CompilerGenerated]
	private void set_CargoParentLeft(Transform value) { }

	[CompilerGenerated]
	private void set_CargoParentRight(Transform value) { }

	[CompilerGenerated]
	private void set_CashZoneSoundView(CashZoneSoundView value) { }

	[CompilerGenerated]
	private void set_CustomizationView(CharacterCustomizationView value) { }

	[CompilerGenerated]
	private void set_DebugLookDirectionView(DebugLookDirectionView value) { }

	[CompilerGenerated]
	private void set_DebugShotPositionView(DebugShotPositionView value) { }

	[CompilerGenerated]
	private void set_DroppedItemAnimationHelperManualBehavior(DroppedItemAnimationHelperManualBehavior value) { }

	[CompilerGenerated]
	private void set_FollowCamera(Transform value) { }

	[CompilerGenerated]
	private void set_FollowCameraCloseToGround(Transform value) { }

	[CompilerGenerated]
	private void set_FollowCameraKnockout(Transform value) { }

	[CompilerGenerated]
	private void set_FollowCameraVehicle(Transform value) { }

	[CompilerGenerated]
	private void set_FollowCameraVehicleSpring(Transform value) { }

	[CompilerGenerated]
	private void set_FootstepsEventView(CharacterFootstepsEventView value) { }

	[CompilerGenerated]
	private void set_FootstepSoundEmitter(GameObject value) { }

	[CompilerGenerated]
	private void set_FootstepWhenTurningEventView(FootstepWhenTurningEventView value) { }

	[CompilerGenerated]
	private void set_GlassBreakerParent(Transform value) { }

	[CompilerGenerated]
	private void set_HandcuffEventView(HandcuffEventView value) { }

	[CompilerGenerated]
	private void set_HeadAdaptationManualBehavior(HeadAdaptationManualBehavior value) { }

	[CompilerGenerated]
	private void set_HeadPosition(Transform value) { }

	[CompilerGenerated]
	private void set_HidingInteractionView(HidingInteractionView value) { }

	[CompilerGenerated]
	private void set_LightProbeReceiver(LightProbeReceiver value) { }

	[CompilerGenerated]
	private void set_LookRotation(Transform value) { }

	[CompilerGenerated]
	private void set_MovementView(CharacterMovementView value) { }

	[CompilerGenerated]
	private void set_NeckAdaptationManualBehavior(HeadAdaptationManualBehavior value) { }

	[CompilerGenerated]
	private void set_PlayerWeaponAnimationView(PlayerWeaponAnimationView value) { }

	[CompilerGenerated]
	private void set_PlayerWeaponParent(Transform value) { }

	[CompilerGenerated]
	private void set_RendersVisibleView(RendersVisibleView value) { }

	[CompilerGenerated]
	private void set_RoomVisitor(AkRoomAwareObject value) { }

	[CompilerGenerated]
	private void set_SetWeaponParent(Transform value) { }

	[CompilerGenerated]
	private void set_SoundEmitter(GameObject value) { }

	[CompilerGenerated]
	private void set_SoundEmitterAkObject(AkGameObj value) { }

	[CompilerGenerated]
	private void set_SpineAdaptationManualBehavior(SpineAdaptationManualBehavior value) { }

	[CompilerGenerated]
	private void set_TargetCollider(CapsuleCollider value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

	[CompilerGenerated]
	private void set_UsableItemParent(Transform value) { }

	[CompilerGenerated]
	private void set_WaterEffectsParticleSystem(ParticleSystem value) { }

	[CompilerGenerated]
	private void set_WeaponParent(Transform value) { }

	[CompilerGenerated]
	private void set_WetnessBoundsView(SoakingBoundsView value) { }

	[CompilerGenerated]
	private void set_WithWeaponAnimationView(CharacterWithWeaponAnimationView value) { }

	public void Update() { }

}

