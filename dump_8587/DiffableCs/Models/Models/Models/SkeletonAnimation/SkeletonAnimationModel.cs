namespace Models.Models.SkeletonAnimation;

public class SkeletonAnimationModel
{
	private readonly ITransformModel _transformModel; //Field offset: 0x10
	private readonly BattleCharacterSkeletonDeformationConfig _battleCharacterSkeletonDeformationDescription; //Field offset: 0x18
	private readonly CrouchModel _crouchModel; //Field offset: 0x20
	private readonly LookDirectionModel _lookDirectionModel; //Field offset: 0x28
	private readonly IPrimitiveModel<Boolean> _isSprintingModel; //Field offset: 0x30
	private readonly IWeaponModel _weaponModel; //Field offset: 0x38
	private readonly BattleStanceModel _battleStanceModel; //Field offset: 0x40
	private readonly ArmedModel _armedModel; //Field offset: 0x48
	private readonly UsableItemModel _usableItemModel; //Field offset: 0x50
	private readonly ThrowableItemModel _throwableItemModel; //Field offset: 0x58
	private readonly IBattleCharacterStateModel _battleCharacterStateModel; //Field offset: 0x60
	private readonly ArrestTargetModel _arrestTargetModel; //Field offset: 0x68
	private readonly BecomeRobberModel _becomeRobberModel; //Field offset: 0x70
	private readonly InVehicleModel _inVehicleModel; //Field offset: 0x78
	private readonly KnockdownModel _knockdownModel; //Field offset: 0x80
	private readonly CharacterCargoModel _cargoModel; //Field offset: 0x88
	private readonly ItemActionProcessModel _itemActionProcessModel; //Field offset: 0x90
	private readonly ICustomizationModel _customizationModel; //Field offset: 0x98
	private readonly KnockoutModel _knockoutModel; //Field offset: 0xA0
	private readonly MeleeAttackModel _meleeAttackModel; //Field offset: 0xA8
	private readonly BreakColliderModel _breakColliderModel; //Field offset: 0xB0
	private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState; //Field offset: 0xB8
	private readonly EmotionModel _emotionModel; //Field offset: 0xC0
	private readonly SurrenderStateModel _surrenderStateModel; //Field offset: 0xC8
	private readonly ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0xD0
	private readonly IPrimitiveModel<PlayerRoleDescription> _role; //Field offset: 0xD8
	private readonly IPrimitiveModel<Int64> _timerFalling; //Field offset: 0xE0
	[CompilerGenerated]
	private float <RelativeVelocity>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private Vector2 <RelativeVelocityDirection>k__BackingField; //Field offset: 0xEC
	[CompilerGenerated]
	private Vector2 <MoveModePrev>k__BackingField; //Field offset: 0xF4
	[CompilerGenerated]
	private Vector2 <MoveMode>k__BackingField; //Field offset: 0xFC
	[CompilerGenerated]
	private float <Sprint>k__BackingField; //Field offset: 0x104
	[CompilerGenerated]
	private float <Crouch>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private Vector3 <Deformation>k__BackingField; //Field offset: 0x10C

	public float Crouch
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public Vector3 Deformation
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 22
	}

	public Vector2 MoveMode
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Vector2 MoveModePrev
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public float RelativeVelocity
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public Vector2 RelativeVelocityDirection
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public float Sprint
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public SkeletonAnimationModel(BattleCharacterConfig battleCharacterConfig, ITransformModel transformModel, CrouchModel crouchModel, LookDirectionModel lookDirectionModel, IPrimitiveModel<Boolean> isSprintingModel, IWeaponModel weaponModel, BattleStanceModel battleStanceModel, ArmedModel armedModel, UsableItemModel usableItemModel, IBattleCharacterStateModel battleCharacterStateModel, ArrestTargetModel arrestTargetModel, BecomeRobberModel becomeRobberModel, InVehicleModel inVehicleModel, KnockdownModel knockdownModel, CharacterCargoModel cargoModel, ThrowableItemModel throwableItemModel, ItemActionProcessModel itemActionProcessModel, ICustomizationModel customizationModel, KnockoutModel knockoutModel, MeleeAttackModel meleeAttackModel, BreakColliderModel breakColliderModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState, EmotionModel emotionModel, SurrenderStateModel surrenderStateModel, ProlongedInteractionModel prolongedInteractionModel, IPrimitiveModel<PlayerRoleDescription> role, IPrimitiveModel<Int64> timerFalling) { }

	public void ApplyBodyDeformation(SkeletonModel skeletonModel, in Quaternion deformation2, in Quaternion deformation3) { }

	public void ApplyHeadDeformation(SkeletonModel skeletonModel, in Quaternion diff) { }

	public void ApplyNeckDeformation(SkeletonModel skeletonModel, in Quaternion diff) { }

	public EmotionDescription CalculateEmotionByData() { }

	public CharacterSexDescription CalculateSexByData() { }

	[CompilerGenerated]
	public float get_Crouch() { }

	[CompilerGenerated]
	public Vector3 get_Deformation() { }

	[CompilerGenerated]
	public Vector2 get_MoveMode() { }

	[CompilerGenerated]
	public Vector2 get_MoveModePrev() { }

	[CompilerGenerated]
	public float get_RelativeVelocity() { }

	[CompilerGenerated]
	public Vector2 get_RelativeVelocityDirection() { }

	[CompilerGenerated]
	public float get_Sprint() { }

	private BattleCharacterAnimatorStateDescription GetAnimatorArrestingState(long now) { }

	private BattleCharacterAnimatorStateDescription GetAnimatorBecomeRobberState(long now) { }

	private BattleCharacterAnimatorStateDescription GetAnimatorInVehicleState(WorldEntitiesModel worldEntitiesModel, long now) { }

	private BattleCharacterAnimatorStateDescription GetAnimatorKnockdownState() { }

	private BattleCharacterAnimatorStateDescription GetAnimatorKnockoutInState() { }

	public BattleCharacterAnimatorMaskDescription GetAnimatorMask(long now, WorldEntitiesModel worldEntitiesModel) { }

	private BattleCharacterAnimatorStateDescription GetAnimatorMovementState(BattleCharacterAnimatorStateDescription prevState, float prevNativeMotionTimeValue) { }

	public BattleCharacterAnimatorStateDescription GetAnimatorState(long now, float dt, BattleCharacterAnimatorStateDescription prevState, float prevNativeMotionTimeValue, WorldEntitiesModel worldEntitiesModel) { }

	private BattleCharacterAnimatorStateDescription GetAnimatorSwimmingState(BattleCharacterAnimatorStateDescription prevState, float prevNativeMotionTimeValue) { }

	private BattleCharacterAnimatorStateDescription GetAnimatorUseItemCastAndPostCastSpecialState() { }

	private BattleCharacterAnimatorStateDescription GetEmotionState(long now) { }

	public Quaternion GetHeadDeformation(in Quaternion oldRotation, in Quaternion lookRotation, float headDeformationWeight) { }

	public float GetHeadDeformationWeight(float currentWeight, float relativeVelocity, float dt) { }

	private float GetHeadTargetWeight(float relativeVelocity) { }

	public Quaternion GetLookRotationByData() { }

	public Quaternion GetNeckDeformation(in Quaternion oldRotation, in Quaternion lookRotation, float headDeformationWeight) { }

	public float GetNeckDeformationWeight(float currentWeight, float relativeVelocity, float dt) { }

	public Quaternion GetSkeletonBodyDeformation(float lookYaw, float yaw, float pitch, in Vector3 deformationMod) { }

	public Quaternion GetSkeletonBodyDeformationByData(in Vector3 deformationMod) { }

	public Vector3 GetSkeletonBodyDeformationMod(in Vector3 currentDeformation, float crouch, float dt) { }

	public Quaternion GetSkeletonWorldOrientation() { }

	public bool IsBecomeRobberPostCastStateByData(long now) { }

	public bool IsBecomeRobberPreCastStateByData(long now) { }

	public bool IsEmotionPrecast(long now) { }

	public Quaternion LimitHeadLookRotation(in Quaternion bodyWorldOrientation, in Quaternion lookRotation) { }

	public void ResetOnRespawn() { }

	[CompilerGenerated]
	public void set_Crouch(float value) { }

	[CompilerGenerated]
	public void set_Deformation(Vector3 value) { }

	[CompilerGenerated]
	public void set_MoveMode(Vector2 value) { }

	[CompilerGenerated]
	public void set_MoveModePrev(Vector2 value) { }

	[CompilerGenerated]
	public void set_RelativeVelocity(float value) { }

	[CompilerGenerated]
	public void set_RelativeVelocityDirection(Vector2 value) { }

	[CompilerGenerated]
	public void set_Sprint(float value) { }

	public bool TryGetSpineAdaptationMask(out Quaternion adaptedRotation) { }

}

