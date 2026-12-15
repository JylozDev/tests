namespace Game.Global.Reputation;

public class ReputationSceneModel
{
	[CompilerGenerated]
	private ReputationCameraType <CameraType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <NeedUseResetRotation>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private float <ResetRotation>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly AnimationModel <AnimationModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CharacterRotationModel <YawCharacterRotationModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private CharacterTemporaryModel <Character>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly DitheringModel <MaleDithering>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly DitheringModel <FemaleDithering>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly SkinLoadingModel<CustomizationMaleSnapshotModel> <MaleLoadingModel>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly SkinLoadingModel<CustomizationFemaleSnapshotModel> <FemaleLoadingModel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly SkinLoadingModel<String> <CarLoadingModel>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly SkinLoadingModel<String> <HelicopterLoadingModel>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly SkinLoadingModel<String> <WeaponLoadingModel>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly SkinLoadingModel<String> <EmotionLoadingModel>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private CancellationTokenSource <LoadingSource>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private CancellationTokenSource <UnloadingSource>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private bool <Loaded>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private Task <SkinCenterSpritesLoadingTask>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly CharacterCustomizationModel <MaleCustomizationModel>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly CharacterCustomizationModel <FemaleCustomizationModel>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly ZoomModel <ZoomModel>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private readonly CustomizeSceneRotationModel <MaleRotationModel>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly CustomizeSceneRotationModel <FemaleRotationModel>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly SceneRotationInputModel <SceneRotationInputModel>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly SceneTattooInputModel <SceneTattooInputModel>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private bool <IsWeaponVisible>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private bool <IsCarVisible>k__BackingField; //Field offset: 0xD1
	[CompilerGenerated]
	private bool <IsHelicopterVisible>k__BackingField; //Field offset: 0xD2

	public AnimationModel AnimationModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReputationCameraType CameraType
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public SkinLoadingModel<String> CarLoadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterTemporaryModel Character
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SkinLoadingModel<String> EmotionLoadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterCustomizationModel FemaleCustomizationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DitheringModel FemaleDithering
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SkinLoadingModel<CustomizationFemaleSnapshotModel> FemaleLoadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CustomizeSceneRotationModel FemaleRotationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SkinLoadingModel<String> HelicopterLoadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsCarVisible
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool IsHelicopterVisible
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool IsWeaponVisible
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public bool Loaded
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public CancellationTokenSource LoadingSource
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CharacterCustomizationModel MaleCustomizationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public DitheringModel MaleDithering
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SkinLoadingModel<CustomizationMaleSnapshotModel> MaleLoadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CustomizeSceneRotationModel MaleRotationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool NeedUseResetRotation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public float ResetRotation
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public SceneRotationInputModel SceneRotationInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SceneTattooInputModel SceneTattooInputModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Task SkinCenterSpritesLoadingTask
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public CancellationTokenSource UnloadingSource
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public SkinLoadingModel<String> WeaponLoadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterRotationModel YawCharacterRotationModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ZoomModel ZoomModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public ReputationSceneModel() { }

	[CompilerGenerated]
	public AnimationModel get_AnimationModel() { }

	[CompilerGenerated]
	public ReputationCameraType get_CameraType() { }

	[CompilerGenerated]
	public SkinLoadingModel<String> get_CarLoadingModel() { }

	[CompilerGenerated]
	public CharacterTemporaryModel get_Character() { }

	[CompilerGenerated]
	public SkinLoadingModel<String> get_EmotionLoadingModel() { }

	[CompilerGenerated]
	public CharacterCustomizationModel get_FemaleCustomizationModel() { }

	[CompilerGenerated]
	public DitheringModel get_FemaleDithering() { }

	[CompilerGenerated]
	public SkinLoadingModel<CustomizationFemaleSnapshotModel> get_FemaleLoadingModel() { }

	[CompilerGenerated]
	public CustomizeSceneRotationModel get_FemaleRotationModel() { }

	[CompilerGenerated]
	public SkinLoadingModel<String> get_HelicopterLoadingModel() { }

	[CompilerGenerated]
	public bool get_IsCarVisible() { }

	[CompilerGenerated]
	public bool get_IsHelicopterVisible() { }

	[CompilerGenerated]
	public bool get_IsWeaponVisible() { }

	[CompilerGenerated]
	public bool get_Loaded() { }

	[CompilerGenerated]
	public CancellationTokenSource get_LoadingSource() { }

	[CompilerGenerated]
	public CharacterCustomizationModel get_MaleCustomizationModel() { }

	[CompilerGenerated]
	public DitheringModel get_MaleDithering() { }

	[CompilerGenerated]
	public SkinLoadingModel<CustomizationMaleSnapshotModel> get_MaleLoadingModel() { }

	[CompilerGenerated]
	public CustomizeSceneRotationModel get_MaleRotationModel() { }

	[CompilerGenerated]
	public bool get_NeedUseResetRotation() { }

	[CompilerGenerated]
	public float get_ResetRotation() { }

	[CompilerGenerated]
	public SceneRotationInputModel get_SceneRotationInputModel() { }

	[CompilerGenerated]
	public SceneTattooInputModel get_SceneTattooInputModel() { }

	[CompilerGenerated]
	public Task get_SkinCenterSpritesLoadingTask() { }

	[CompilerGenerated]
	public CancellationTokenSource get_UnloadingSource() { }

	[CompilerGenerated]
	public SkinLoadingModel<String> get_WeaponLoadingModel() { }

	[CompilerGenerated]
	public CharacterRotationModel get_YawCharacterRotationModel() { }

	[CompilerGenerated]
	public ZoomModel get_ZoomModel() { }

	[CompilerGenerated]
	public void set_CameraType(ReputationCameraType value) { }

	[CompilerGenerated]
	public void set_Character(CharacterTemporaryModel value) { }

	[CompilerGenerated]
	public void set_IsCarVisible(bool value) { }

	[CompilerGenerated]
	public void set_IsHelicopterVisible(bool value) { }

	[CompilerGenerated]
	public void set_IsWeaponVisible(bool value) { }

	[CompilerGenerated]
	public void set_Loaded(bool value) { }

	[CompilerGenerated]
	public void set_LoadingSource(CancellationTokenSource value) { }

	[CompilerGenerated]
	public void set_NeedUseResetRotation(bool value) { }

	[CompilerGenerated]
	public void set_ResetRotation(float value) { }

	[CompilerGenerated]
	public void set_SkinCenterSpritesLoadingTask(Task value) { }

	[CompilerGenerated]
	public void set_UnloadingSource(CancellationTokenSource value) { }

}

