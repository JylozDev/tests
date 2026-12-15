namespace Game.Global.SkinCenter.Scene;

public class SkinCenterSceneView : MonoBehaviour, ISerializationCallbackReceiver
{
	internal class CameraData
	{
		[CompilerGenerated]
		[SerializeField]
		private SkinCenterCameraType <Type>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		[Tooltip("Уровень горизонта. Уводит пол в альфу")]
		private float <TransparencyHorizonLevel>k__BackingField; //Field offset: 0x14

		public private float TransparencyHorizonLevel
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			private set { } //Length: 6
		}

		public private SkinCenterCameraType Type
		{
			[CompilerGenerated]
			 get { } //Length: 95
			[CompilerGenerated]
			private set { } //Length: 4
		}

		public CameraData() { }

		[CompilerGenerated]
		public float get_TransparencyHorizonLevel() { }

		[CompilerGenerated]
		public SkinCenterCameraType get_Type() { }

		[CompilerGenerated]
		private void set_TransparencyHorizonLevel(float value) { }

		[CompilerGenerated]
		private void set_Type(SkinCenterCameraType value) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private Camera <Camera>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Volume <Volume>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterSceneGroundView <GroundView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private CinemachineBrain <CinemachineBrain>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<SkinCenterCameraType> <StateByCameraType>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<SkinCenterVehicleCameraType> <VehicleCameraType>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<DeviceId> <StateByDevice>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SelectMale>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SelectFemale>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterCharacterZoomView <CharacterZoom>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterCharacterZoomView <WeaponZoom>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterWeaponZoomCamerasView <WeaponZoomCameras>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterWeaponZoomCamerasView <PackPreviewWeaponZoomCameras>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterCharacterZoomView <PackPreviewWeaponZoom>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterWeaponZoomCamerasView <BattlePassPreviewWeaponZoomCameras>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterCharacterZoomView <BattlePassPreviewWeaponZoom>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer[] <GeoRenderers>k__BackingField; //Field offset: 0xA0
	[SerializeField]
	private CameraData[] _cameras; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterCharacterView <Male>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterCharacterView <Female>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	private Transform <VehicleContainer>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterRotationView <VehicleRotateView>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private Transform <WeaponContainer>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterRotationView <WeaponYawRotateView>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterRotationView <WeaponRollRotateView>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterDelayedRotationResetView <WeaponDelayedRotationResetView>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterRotationConstrainView <WeaponRollRotationConstrainView>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	[SerializeField]
	private Transform <CryptoCoinsContainer>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterRotationView <CryptoCoinsRotateView>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[SerializeField]
	private Transform <CrateContainer>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterRotationView <CrateRotateView>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[SerializeField]
	private Transform <BattlePassSeasonContainer>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[SerializeField]
	private ShadowsQualityPreset <ShadowsQualityPreset>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	[SerializeField]
	private bool <HasWeaponCustomization>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	[SerializeField]
	private bool <HasCarCustomization>k__BackingField; //Field offset: 0x129
	[CompilerGenerated]
	[SerializeField]
	private bool <HasHelicopterCustomization>k__BackingField; //Field offset: 0x12A
	[CompilerGenerated]
	[SerializeField]
	private bool <HasEmotionCustomization>k__BackingField; //Field offset: 0x12B
	[CompilerGenerated]
	[SerializeField]
	private bool <HasCryptoCoinsCustomization>k__BackingField; //Field offset: 0x12C
	[CompilerGenerated]
	[SerializeField]
	private bool <HasCrateCustomization>k__BackingField; //Field offset: 0x12D
	[CompilerGenerated]
	[SerializeField]
	private bool <HasBattlePassSeason>k__BackingField; //Field offset: 0x12E
	private LightRenderingMode _additionalLightsMode; //Field offset: 0x130
	private bool _additionalLightsShadows; //Field offset: 0x134
	private ShadowsQualityPreset _rememberedShadowsQualityPreset; //Field offset: 0x138
	private readonly Dictionary<SkinCenterCameraType, CameraData> _camerasData; //Field offset: 0x140
	[CompilerGenerated]
	private ReadOnlyDictionaryNonAlloc<SkinCenterCameraType, CameraData> <CamerasData>k__BackingField; //Field offset: 0x148

	public private SkinCenterCharacterZoomView BattlePassPreviewWeaponZoom
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterWeaponZoomCamerasView BattlePassPreviewWeaponZoomCameras
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform BattlePassSeasonContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Camera Camera
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnlyDictionaryNonAlloc<SkinCenterCameraType, CameraData> CamerasData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterCharacterZoomView CharacterZoom
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CinemachineBrain CinemachineBrain
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform CrateContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterRotationView CrateRotateView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform CryptoCoinsContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterRotationView CryptoCoinsRotateView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterCharacterView Female
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private MeshRenderer[] GeoRenderers
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterSceneGroundView GroundView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool HasBattlePassSeason
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool HasCarCustomization
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool HasCrateCustomization
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool HasCryptoCoinsCustomization
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool HasEmotionCustomization
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool HasHelicopterCustomization
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	[Header("What does customization contain")]
	public private bool HasWeaponCustomization
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private SkinCenterCharacterView Male
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterCharacterZoomView PackPreviewWeaponZoom
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterWeaponZoomCamerasView PackPreviewWeaponZoomCameras
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private GameObject SelectFemale
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject SelectMale
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ShadowsQualityPreset ShadowsQualityPreset
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private EnumStateElement<SkinCenterCameraType> StateByCameraType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<DeviceId> StateByDevice
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<SkinCenterVehicleCameraType> VehicleCameraType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform VehicleContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterRotationView VehicleRotateView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Volume Volume
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform WeaponContainer
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterDelayedRotationResetView WeaponDelayedRotationResetView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterRotationView WeaponRollRotateView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterRotationConstrainView WeaponRollRotationConstrainView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterRotationView WeaponYawRotateView
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private SkinCenterCharacterZoomView WeaponZoom
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SkinCenterWeaponZoomCamerasView WeaponZoomCameras
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SkinCenterSceneView() { }

	private void Awake() { }

	[CompilerGenerated]
	public SkinCenterCharacterZoomView get_BattlePassPreviewWeaponZoom() { }

	[CompilerGenerated]
	public SkinCenterWeaponZoomCamerasView get_BattlePassPreviewWeaponZoomCameras() { }

	[CompilerGenerated]
	public Transform get_BattlePassSeasonContainer() { }

	[CompilerGenerated]
	public Camera get_Camera() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<SkinCenterCameraType, CameraData> get_CamerasData() { }

	[CompilerGenerated]
	public SkinCenterCharacterZoomView get_CharacterZoom() { }

	[CompilerGenerated]
	public CinemachineBrain get_CinemachineBrain() { }

	[CompilerGenerated]
	public Transform get_CrateContainer() { }

	[CompilerGenerated]
	public SkinCenterRotationView get_CrateRotateView() { }

	[CompilerGenerated]
	public Transform get_CryptoCoinsContainer() { }

	[CompilerGenerated]
	public SkinCenterRotationView get_CryptoCoinsRotateView() { }

	[CompilerGenerated]
	public SkinCenterCharacterView get_Female() { }

	[CompilerGenerated]
	public MeshRenderer[] get_GeoRenderers() { }

	[CompilerGenerated]
	public SkinCenterSceneGroundView get_GroundView() { }

	[CompilerGenerated]
	public bool get_HasBattlePassSeason() { }

	[CompilerGenerated]
	public bool get_HasCarCustomization() { }

	[CompilerGenerated]
	public bool get_HasCrateCustomization() { }

	[CompilerGenerated]
	public bool get_HasCryptoCoinsCustomization() { }

	[CompilerGenerated]
	public bool get_HasEmotionCustomization() { }

	[CompilerGenerated]
	public bool get_HasHelicopterCustomization() { }

	[CompilerGenerated]
	public bool get_HasWeaponCustomization() { }

	[CompilerGenerated]
	public SkinCenterCharacterView get_Male() { }

	[CompilerGenerated]
	public SkinCenterCharacterZoomView get_PackPreviewWeaponZoom() { }

	[CompilerGenerated]
	public SkinCenterWeaponZoomCamerasView get_PackPreviewWeaponZoomCameras() { }

	[CompilerGenerated]
	public GameObject get_SelectFemale() { }

	[CompilerGenerated]
	public GameObject get_SelectMale() { }

	[CompilerGenerated]
	public ShadowsQualityPreset get_ShadowsQualityPreset() { }

	[CompilerGenerated]
	public EnumStateElement<SkinCenterCameraType> get_StateByCameraType() { }

	[CompilerGenerated]
	public EnumStateElement<DeviceId> get_StateByDevice() { }

	[CompilerGenerated]
	public EnumStateElement<SkinCenterVehicleCameraType> get_VehicleCameraType() { }

	[CompilerGenerated]
	public Transform get_VehicleContainer() { }

	[CompilerGenerated]
	public SkinCenterRotationView get_VehicleRotateView() { }

	[CompilerGenerated]
	public Volume get_Volume() { }

	[CompilerGenerated]
	public Transform get_WeaponContainer() { }

	[CompilerGenerated]
	public SkinCenterDelayedRotationResetView get_WeaponDelayedRotationResetView() { }

	[CompilerGenerated]
	public SkinCenterRotationView get_WeaponRollRotateView() { }

	[CompilerGenerated]
	public SkinCenterRotationConstrainView get_WeaponRollRotationConstrainView() { }

	[CompilerGenerated]
	public SkinCenterRotationView get_WeaponYawRotateView() { }

	[CompilerGenerated]
	public SkinCenterCharacterZoomView get_WeaponZoom() { }

	[CompilerGenerated]
	public SkinCenterWeaponZoomCamerasView get_WeaponZoomCameras() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	private void RememberSettings(UniversalRenderPipelineAsset asset) { }

	[CompilerGenerated]
	private void set_BattlePassPreviewWeaponZoom(SkinCenterCharacterZoomView value) { }

	[CompilerGenerated]
	private void set_BattlePassPreviewWeaponZoomCameras(SkinCenterWeaponZoomCamerasView value) { }

	[CompilerGenerated]
	private void set_BattlePassSeasonContainer(Transform value) { }

	[CompilerGenerated]
	private void set_Camera(Camera value) { }

	[CompilerGenerated]
	private void set_CamerasData(ReadOnlyDictionaryNonAlloc<SkinCenterCameraType, CameraData> value) { }

	[CompilerGenerated]
	private void set_CharacterZoom(SkinCenterCharacterZoomView value) { }

	[CompilerGenerated]
	private void set_CinemachineBrain(CinemachineBrain value) { }

	[CompilerGenerated]
	private void set_CrateContainer(Transform value) { }

	[CompilerGenerated]
	private void set_CrateRotateView(SkinCenterRotationView value) { }

	[CompilerGenerated]
	private void set_CryptoCoinsContainer(Transform value) { }

	[CompilerGenerated]
	private void set_CryptoCoinsRotateView(SkinCenterRotationView value) { }

	[CompilerGenerated]
	private void set_Female(SkinCenterCharacterView value) { }

	[CompilerGenerated]
	private void set_GeoRenderers(MeshRenderer[] value) { }

	[CompilerGenerated]
	private void set_GroundView(SkinCenterSceneGroundView value) { }

	[CompilerGenerated]
	private void set_HasBattlePassSeason(bool value) { }

	[CompilerGenerated]
	private void set_HasCarCustomization(bool value) { }

	[CompilerGenerated]
	private void set_HasCrateCustomization(bool value) { }

	[CompilerGenerated]
	private void set_HasCryptoCoinsCustomization(bool value) { }

	[CompilerGenerated]
	private void set_HasEmotionCustomization(bool value) { }

	[CompilerGenerated]
	private void set_HasHelicopterCustomization(bool value) { }

	[CompilerGenerated]
	private void set_HasWeaponCustomization(bool value) { }

	[CompilerGenerated]
	private void set_Male(SkinCenterCharacterView value) { }

	[CompilerGenerated]
	private void set_PackPreviewWeaponZoom(SkinCenterCharacterZoomView value) { }

	[CompilerGenerated]
	private void set_PackPreviewWeaponZoomCameras(SkinCenterWeaponZoomCamerasView value) { }

	[CompilerGenerated]
	private void set_SelectFemale(GameObject value) { }

	[CompilerGenerated]
	private void set_SelectMale(GameObject value) { }

	[CompilerGenerated]
	private void set_ShadowsQualityPreset(ShadowsQualityPreset value) { }

	[CompilerGenerated]
	private void set_StateByCameraType(EnumStateElement<SkinCenterCameraType> value) { }

	[CompilerGenerated]
	private void set_StateByDevice(EnumStateElement<DeviceId> value) { }

	[CompilerGenerated]
	private void set_VehicleCameraType(EnumStateElement<SkinCenterVehicleCameraType> value) { }

	[CompilerGenerated]
	private void set_VehicleContainer(Transform value) { }

	[CompilerGenerated]
	private void set_VehicleRotateView(SkinCenterRotationView value) { }

	[CompilerGenerated]
	private void set_Volume(Volume value) { }

	[CompilerGenerated]
	private void set_WeaponContainer(Transform value) { }

	[CompilerGenerated]
	private void set_WeaponDelayedRotationResetView(SkinCenterDelayedRotationResetView value) { }

	[CompilerGenerated]
	private void set_WeaponRollRotateView(SkinCenterRotationView value) { }

	[CompilerGenerated]
	private void set_WeaponRollRotationConstrainView(SkinCenterRotationConstrainView value) { }

	[CompilerGenerated]
	private void set_WeaponYawRotateView(SkinCenterRotationView value) { }

	[CompilerGenerated]
	private void set_WeaponZoom(SkinCenterCharacterZoomView value) { }

	[CompilerGenerated]
	private void set_WeaponZoomCameras(SkinCenterWeaponZoomCamerasView value) { }

	public void SetShow(bool needShow) { }

	private void UpdateAdditionalLightAndShadowSettings(bool needShow) { }

}

