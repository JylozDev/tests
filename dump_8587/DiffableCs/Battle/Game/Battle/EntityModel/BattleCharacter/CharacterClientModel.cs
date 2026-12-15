namespace Game.Battle.EntityModel.BattleCharacter;

public abstract class CharacterClientModel
{
	[CompilerGenerated]
	private readonly MovementTimeline <MovementTimeline>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly RotationTimeline <LookRotationTimeline>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly RotationTimeline <RotationTimeline>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly MovementModel <Movement>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly SetMovementModel <SetMovement>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly CharacterRotationModel <RotationModel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly CharacterRotationModel <RotationInterpolated>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly CharacterRelativeVelocityModel <RelativeVelocityModel>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private CharacterMovementIntentionDirectionModel <MovementIntentionDirectionModel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly BattleCharacterHitsModel <SelfHitsModel>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly StateAnimationModel <StateAnimationModel>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly CharacterReloadingModel <CharacterReloadingModel>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly CharacterCrouchModel <CharacterCrouchModel>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly SelectedItemModel <SelectedItemModel>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly CharacterHeadManualControlRulesModel <CharacterHeadManualControlRulesModel>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly CharacterArmedModel <CharacterArmedModel>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly CharacterTurningModel <CharacterTurningModel>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly BattleCharacterVisibleModel <VisibleModel>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly CharacterVelocityModel <VelocityModel>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly CharacterSexModel <SexModel>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly IsHiddenModel <IsHiddenModel>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly CharacterFireModel <CharacterFireModel>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly CharacterMeleeAttackProgressModel <MeleeAttackProgressModel>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly BlendArgs <BlendArgs>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly CharacterAimingModel <CharacterAimingModel>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly CharacterFirstFootstepSoundModel <FirstFootstepSoundModel>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly CharacterUnderGasModel <CharacterUnderGasModel>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly SkinLoadingModel<CustomizationMaleSnapshotModel> <MaleSkinLoadingModel>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly SkinLoadingModel<CustomizationFemaleSnapshotModel> <FemaleSkinLoadingModel>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly CharacterCustomizationViewModel <CharacterCustomizationViewModel>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly CharacterCustomizationModel <CharacterCustomizationModel>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly CharacterUseItemModel <CharacterUseItemModel>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly CompositeSharedMaterialsProvider <CompositeMaterialsProvider>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly CharacterWaterZonesModel <CharacterWaterZonesModel>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private float <SqrDistanceToPlayer>k__BackingField; //Field offset: 0x120

	public BlendArgs BlendArgs
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterAimingModel CharacterAimingModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterArmedModel CharacterArmedModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterCrouchModel CharacterCrouchModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterCustomizationModel CharacterCustomizationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterCustomizationViewModel CharacterCustomizationViewModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterFireModel CharacterFireModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterHeadManualControlRulesModel CharacterHeadManualControlRulesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterReloadingModel CharacterReloadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterTurningModel CharacterTurningModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterUnderGasModel CharacterUnderGasModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterUseItemModel CharacterUseItemModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterWaterZonesModel CharacterWaterZonesModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CompositeSharedMaterialsProvider CompositeMaterialsProvider
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SkinLoadingModel<CustomizationFemaleSnapshotModel> FemaleSkinLoadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterFirstFootstepSoundModel FirstFootstepSoundModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public IsHiddenModel IsHiddenModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public RotationTimeline LookRotationTimeline
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SkinLoadingModel<CustomizationMaleSnapshotModel> MaleSkinLoadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterMeleeAttackProgressModel MeleeAttackProgressModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public MovementModel Movement
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterMovementIntentionDirectionModel MovementIntentionDirectionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public MovementTimeline MovementTimeline
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterRelativeVelocityModel RelativeVelocityModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterRotationModel RotationInterpolated
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterRotationModel RotationModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RotationTimeline RotationTimeline
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SelectedItemModel SelectedItemModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleCharacterHitsModel SelfHitsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SetMovementModel SetMovement
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterSexModel SexModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public float SqrDistanceToPlayer
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public StateAnimationModel StateAnimationModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterVelocityModel VelocityModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterVisibleModel VisibleModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	protected CharacterClientModel(BattleCharacterModel serverModel) { }

	[CompilerGenerated]
	public BlendArgs get_BlendArgs() { }

	[CompilerGenerated]
	public CharacterAimingModel get_CharacterAimingModel() { }

	[CompilerGenerated]
	public CharacterArmedModel get_CharacterArmedModel() { }

	[CompilerGenerated]
	public CharacterCrouchModel get_CharacterCrouchModel() { }

	[CompilerGenerated]
	public CharacterCustomizationModel get_CharacterCustomizationModel() { }

	[CompilerGenerated]
	public CharacterCustomizationViewModel get_CharacterCustomizationViewModel() { }

	[CompilerGenerated]
	public CharacterFireModel get_CharacterFireModel() { }

	[CompilerGenerated]
	public CharacterHeadManualControlRulesModel get_CharacterHeadManualControlRulesModel() { }

	[CompilerGenerated]
	public CharacterReloadingModel get_CharacterReloadingModel() { }

	[CompilerGenerated]
	public CharacterTurningModel get_CharacterTurningModel() { }

	[CompilerGenerated]
	public CharacterUnderGasModel get_CharacterUnderGasModel() { }

	[CompilerGenerated]
	public CharacterUseItemModel get_CharacterUseItemModel() { }

	[CompilerGenerated]
	public CharacterWaterZonesModel get_CharacterWaterZonesModel() { }

	[CompilerGenerated]
	public CompositeSharedMaterialsProvider get_CompositeMaterialsProvider() { }

	[CompilerGenerated]
	public SkinLoadingModel<CustomizationFemaleSnapshotModel> get_FemaleSkinLoadingModel() { }

	[CompilerGenerated]
	public CharacterFirstFootstepSoundModel get_FirstFootstepSoundModel() { }

	[CompilerGenerated]
	public IsHiddenModel get_IsHiddenModel() { }

	[CompilerGenerated]
	public RotationTimeline get_LookRotationTimeline() { }

	[CompilerGenerated]
	public SkinLoadingModel<CustomizationMaleSnapshotModel> get_MaleSkinLoadingModel() { }

	[CompilerGenerated]
	public CharacterMeleeAttackProgressModel get_MeleeAttackProgressModel() { }

	[CompilerGenerated]
	public MovementModel get_Movement() { }

	[CompilerGenerated]
	public CharacterMovementIntentionDirectionModel get_MovementIntentionDirectionModel() { }

	[CompilerGenerated]
	public MovementTimeline get_MovementTimeline() { }

	[CompilerGenerated]
	public CharacterRelativeVelocityModel get_RelativeVelocityModel() { }

	[CompilerGenerated]
	public CharacterRotationModel get_RotationInterpolated() { }

	[CompilerGenerated]
	public CharacterRotationModel get_RotationModel() { }

	[CompilerGenerated]
	public RotationTimeline get_RotationTimeline() { }

	[CompilerGenerated]
	public SelectedItemModel get_SelectedItemModel() { }

	[CompilerGenerated]
	public BattleCharacterHitsModel get_SelfHitsModel() { }

	[CompilerGenerated]
	public SetMovementModel get_SetMovement() { }

	[CompilerGenerated]
	public CharacterSexModel get_SexModel() { }

	[CompilerGenerated]
	public float get_SqrDistanceToPlayer() { }

	[CompilerGenerated]
	public StateAnimationModel get_StateAnimationModel() { }

	[CompilerGenerated]
	public CharacterVelocityModel get_VelocityModel() { }

	[CompilerGenerated]
	public BattleCharacterVisibleModel get_VisibleModel() { }

	[CompilerGenerated]
	protected void set_MovementIntentionDirectionModel(CharacterMovementIntentionDirectionModel value) { }

	[CompilerGenerated]
	public void set_SqrDistanceToPlayer(float value) { }

}

