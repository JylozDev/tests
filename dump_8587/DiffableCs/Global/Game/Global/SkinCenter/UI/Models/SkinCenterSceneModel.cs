namespace Game.Global.SkinCenter.UI.Models;

public class SkinCenterSceneModel
{
	[CompilerGenerated]
	private SkinCenterCameraType <CameraType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly AnimationModel <AnimationModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly CharacterRotationModel <YawCharacterRotationModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CharacterRotationModel <RollCharacterRotationModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ShadowModel <ShadowModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private SkinCenterTemporaryModel <TemporaryModel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly SkinCenterShopPackPreviewModel <ShopPackPreviewModel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly DitheringModel <MaleDithering>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly DitheringModel <FemaleDithering>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly SkinLoadingModel<CustomizationMaleSnapshotModel> <MaleLoadingModel>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly SkinLoadingModel<CustomizationFemaleSnapshotModel> <FemaleLoadingModel>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly SkinLoadingModel<String> <CarLoadingModel>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly SkinLoadingModel<String> <HelicopterLoadingModel>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly SkinLoadingModel<ValueTuple`2<String, Int32>> <WeaponLoadingModel>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly SkinLoadingModel<String> <EmotionLoadingModel>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly SkinLoadingModel<SkinCenterCryptoCoinsViewDescription> <CryptoCoinsLoadingModel>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly SkinLoadingModel<Boolean> <CrateLoadingModel>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private CancellationTokenSource <LoadingSource>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private CancellationTokenSource <UnloadingSource>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private bool <Loaded>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private Task <SkinCenterSpritesLoadingTask>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private readonly CharacterCustomizationModel <MaleCustomizationModel>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private readonly CharacterCustomizationModel <FemaleCustomizationModel>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private readonly CharacterShadowModel <MaleShadow>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private readonly CharacterShadowModel <FemaleShadow>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private readonly ZoomModel <ZoomModel>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private readonly CustomizeSceneRotationModel <MaleRotationModel>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private readonly CustomizeSceneRotationModel <FemaleRotationModel>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private readonly SceneRotationInputModel <SceneRotationInputModel>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private readonly CustomizeSceneRotationModel <VehicleRotationModel>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private readonly CustomizeSceneRotationModel <WeaponRotationYawModel>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private readonly CustomizeSceneRotationModel <WeaponRotationRollModel>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private readonly CustomizeSceneRotationModel <CryptoCoinsRotationModel>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private readonly CustomizeSceneRotationModel <CrateRotationModel>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private readonly SceneTattooInputModel <SceneTattooInputModel>k__BackingField; //Field offset: 0x120

	public AnimationModel AnimationModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SkinCenterCameraType CameraType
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

	public SkinLoadingModel<Boolean> CrateLoadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CustomizeSceneRotationModel CrateRotationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SkinLoadingModel<SkinCenterCryptoCoinsViewDescription> CryptoCoinsLoadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CustomizeSceneRotationModel CryptoCoinsRotationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SkinLoadingModel<String> EmotionLoadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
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

	public CharacterShadowModel FemaleShadow
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SkinLoadingModel<String> HelicopterLoadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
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
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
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

	public CharacterShadowModel MaleShadow
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterRotationModel RollCharacterRotationModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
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

	public ShadowModel ShadowModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SkinCenterShopPackPreviewModel ShopPackPreviewModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Task SkinCenterSpritesLoadingTask
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public SkinCenterTemporaryModel TemporaryModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CancellationTokenSource UnloadingSource
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public CustomizeSceneRotationModel VehicleRotationModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SkinLoadingModel<ValueTuple`2<String, Int32>> WeaponLoadingModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CustomizeSceneRotationModel WeaponRotationRollModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CustomizeSceneRotationModel WeaponRotationYawModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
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

	public SkinCenterSceneModel() { }

	[CompilerGenerated]
	public AnimationModel get_AnimationModel() { }

	[CompilerGenerated]
	public SkinCenterCameraType get_CameraType() { }

	[CompilerGenerated]
	public SkinLoadingModel<String> get_CarLoadingModel() { }

	[CompilerGenerated]
	public SkinLoadingModel<Boolean> get_CrateLoadingModel() { }

	[CompilerGenerated]
	public CustomizeSceneRotationModel get_CrateRotationModel() { }

	[CompilerGenerated]
	public SkinLoadingModel<SkinCenterCryptoCoinsViewDescription> get_CryptoCoinsLoadingModel() { }

	[CompilerGenerated]
	public CustomizeSceneRotationModel get_CryptoCoinsRotationModel() { }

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
	public CharacterShadowModel get_FemaleShadow() { }

	[CompilerGenerated]
	public SkinLoadingModel<String> get_HelicopterLoadingModel() { }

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
	public CharacterShadowModel get_MaleShadow() { }

	[CompilerGenerated]
	public CharacterRotationModel get_RollCharacterRotationModel() { }

	[CompilerGenerated]
	public SceneRotationInputModel get_SceneRotationInputModel() { }

	[CompilerGenerated]
	public SceneTattooInputModel get_SceneTattooInputModel() { }

	[CompilerGenerated]
	public ShadowModel get_ShadowModel() { }

	[CompilerGenerated]
	public SkinCenterShopPackPreviewModel get_ShopPackPreviewModel() { }

	[CompilerGenerated]
	public Task get_SkinCenterSpritesLoadingTask() { }

	[CompilerGenerated]
	public SkinCenterTemporaryModel get_TemporaryModel() { }

	[CompilerGenerated]
	public CancellationTokenSource get_UnloadingSource() { }

	[CompilerGenerated]
	public CustomizeSceneRotationModel get_VehicleRotationModel() { }

	[CompilerGenerated]
	public SkinLoadingModel<ValueTuple`2<String, Int32>> get_WeaponLoadingModel() { }

	[CompilerGenerated]
	public CustomizeSceneRotationModel get_WeaponRotationRollModel() { }

	[CompilerGenerated]
	public CustomizeSceneRotationModel get_WeaponRotationYawModel() { }

	[CompilerGenerated]
	public CharacterRotationModel get_YawCharacterRotationModel() { }

	[CompilerGenerated]
	public ZoomModel get_ZoomModel() { }

	[CompilerGenerated]
	public void set_CameraType(SkinCenterCameraType value) { }

	[CompilerGenerated]
	public void set_Loaded(bool value) { }

	[CompilerGenerated]
	public void set_LoadingSource(CancellationTokenSource value) { }

	[CompilerGenerated]
	public void set_SkinCenterSpritesLoadingTask(Task value) { }

	[CompilerGenerated]
	public void set_TemporaryModel(SkinCenterTemporaryModel value) { }

	[CompilerGenerated]
	public void set_UnloadingSource(CancellationTokenSource value) { }

}

