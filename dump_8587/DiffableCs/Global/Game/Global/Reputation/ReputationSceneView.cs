namespace Game.Global.Reputation;

public class ReputationSceneView : MonoBehaviour, ISerializationCallbackReceiver
{
	internal class CameraData
	{
		[CompilerGenerated]
		[SerializeField]
		private ReputationCameraType <Type>k__BackingField; //Field offset: 0x10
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

		public private ReputationCameraType Type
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
		public ReputationCameraType get_Type() { }

		[CompilerGenerated]
		private void set_TransparencyHorizonLevel(float value) { }

		[CompilerGenerated]
		private void set_Type(ReputationCameraType value) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private Camera <Camera>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Volume <Volume>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private CinemachineBrain <CinemachineBrain>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<ReputationCameraType> <StateByCameraType>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<DeviceId> <StateByDevice>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SelectMale>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SelectFemale>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private ReputationCharacterZoomView <CharacterZoom>k__BackingField; //Field offset: 0x58
	[SerializeField]
	private CameraData[] _cameras; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private ReputationCharacterView <Male>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private ReputationCharacterView <Female>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private Transform <CarParent>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private Transform <HelicopterParent>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private ShadowsQualityPreset <ShadowsQualityPreset>k__BackingField; //Field offset: 0x88
	private LightRenderingMode _additionalLightsMode; //Field offset: 0x90
	private bool _additionalLightsShadows; //Field offset: 0x94
	private ShadowsQualityPreset _rememberedShadowsQualityPreset; //Field offset: 0x98
	private readonly Dictionary<ReputationCameraType, CameraData> _camerasData; //Field offset: 0xA0
	[CompilerGenerated]
	private ReadOnlyDictionaryNonAlloc<ReputationCameraType, CameraData> <CamerasData>k__BackingField; //Field offset: 0xA8

	public private Camera Camera
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReadOnlyDictionaryNonAlloc<ReputationCameraType, CameraData> CamerasData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Transform CarParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ReputationCharacterZoomView CharacterZoom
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

	public private ReputationCharacterView Female
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform HelicopterParent
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private ReputationCharacterView Male
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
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

	public private EnumStateElement<ReputationCameraType> StateByCameraType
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

	public private Volume Volume
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ReputationSceneView() { }

	private void Awake() { }

	[CompilerGenerated]
	public Camera get_Camera() { }

	[CompilerGenerated]
	public ReadOnlyDictionaryNonAlloc<ReputationCameraType, CameraData> get_CamerasData() { }

	[CompilerGenerated]
	public Transform get_CarParent() { }

	[CompilerGenerated]
	public ReputationCharacterZoomView get_CharacterZoom() { }

	[CompilerGenerated]
	public CinemachineBrain get_CinemachineBrain() { }

	[CompilerGenerated]
	public ReputationCharacterView get_Female() { }

	[CompilerGenerated]
	public Transform get_HelicopterParent() { }

	[CompilerGenerated]
	public ReputationCharacterView get_Male() { }

	[CompilerGenerated]
	public GameObject get_SelectFemale() { }

	[CompilerGenerated]
	public GameObject get_SelectMale() { }

	[CompilerGenerated]
	public ShadowsQualityPreset get_ShadowsQualityPreset() { }

	[CompilerGenerated]
	public EnumStateElement<ReputationCameraType> get_StateByCameraType() { }

	[CompilerGenerated]
	public EnumStateElement<DeviceId> get_StateByDevice() { }

	[CompilerGenerated]
	public Volume get_Volume() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	private void RememberSettings(UniversalRenderPipelineAsset asset) { }

	[CompilerGenerated]
	private void set_Camera(Camera value) { }

	[CompilerGenerated]
	private void set_CamerasData(ReadOnlyDictionaryNonAlloc<ReputationCameraType, CameraData> value) { }

	[CompilerGenerated]
	private void set_CarParent(Transform value) { }

	[CompilerGenerated]
	private void set_CharacterZoom(ReputationCharacterZoomView value) { }

	[CompilerGenerated]
	private void set_CinemachineBrain(CinemachineBrain value) { }

	[CompilerGenerated]
	private void set_Female(ReputationCharacterView value) { }

	[CompilerGenerated]
	private void set_HelicopterParent(Transform value) { }

	[CompilerGenerated]
	private void set_Male(ReputationCharacterView value) { }

	[CompilerGenerated]
	private void set_SelectFemale(GameObject value) { }

	[CompilerGenerated]
	private void set_SelectMale(GameObject value) { }

	[CompilerGenerated]
	private void set_ShadowsQualityPreset(ShadowsQualityPreset value) { }

	[CompilerGenerated]
	private void set_StateByCameraType(EnumStateElement<ReputationCameraType> value) { }

	[CompilerGenerated]
	private void set_StateByDevice(EnumStateElement<DeviceId> value) { }

	[CompilerGenerated]
	private void set_Volume(Volume value) { }

	public void SetShow(bool needShow) { }

	private void UpdateAdditionalLightAndShadowSettings(bool needShow) { }

}

