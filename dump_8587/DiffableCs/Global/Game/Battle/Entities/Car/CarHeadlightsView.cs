namespace Game.Battle.Entities.Car;

public class CarHeadlightsView : MonoBehaviour
{
	internal class LampGroup
	{
		[CompilerGenerated]
		[SerializeField]
		private float <Intensity>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private List<Renderer> <Renderers>k__BackingField; //Field offset: 0x18
		[SerializeField]
		public Material Material; //Field offset: 0x20
		private Material _materialInstance; //Field offset: 0x28

		public private float Intensity
		{
			[CompilerGenerated]
			 get { } //Length: 6
			[CompilerGenerated]
			private set { } //Length: 6
		}

		public private List<Renderer> Renderers
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public LampGroup() { }

		public void Clear() { }

		[CompilerGenerated]
		public float get_Intensity() { }

		[CompilerGenerated]
		public List<Renderer> get_Renderers() { }

		public void Init() { }

		[CompilerGenerated]
		private void set_Intensity(float value) { }

		[CompilerGenerated]
		private void set_Renderers(List<Renderer> value) { }

		public void SetFloat(int nameID, float value) { }

	}

	private static readonly int PanelLightsProperty; //Field offset: 0x0
	private static readonly int LampIntensityProperty; //Field offset: 0x4
	private static readonly int LightMultiplayerProperty; //Field offset: 0x8
	private static readonly int EnableLight; //Field offset: 0xC
	private static readonly int StartFlashLightTime; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Проблесковые маячки")]
	private List<Renderer> <FlashLightMaterialMeshes>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Лампочки-поворотники")]
	private List<LampGroup> <SideLampMaterialMeshes>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Лампочки на фонари заднего хода")]
	private List<LampGroup> <ReverseLampMaterialMeshes>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Лампочки на тормозных огнях")]
	private List<LampGroup> <BrakeLampMaterialMeshes>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Лампочки на фары б/д света")]
	private List<LampGroup> <FrontLampMaterialMeshes>k__BackingField; //Field offset: 0x40
	[SerializeField]
	[Tooltip("Сила света тормозных огней")]
	private float _breakLight; //Field offset: 0x48
	[SerializeField]
	[Tooltip("Сила света фонарей заднего хода")]
	private float _reverseLight; //Field offset: 0x4C
	[SerializeField]
	[Tooltip("Сила света фонарей б/д света")]
	private float _frontLight; //Field offset: 0x50
	[SerializeField]
	[Tooltip("Сила света поворотников")]
	private float _sideLight; //Field offset: 0x54
	[SerializeField]
	private CarMaterialView _carMaterialView; //Field offset: 0x58
	private Material _flashLightMaterialInstance; //Field offset: 0x60
	private float _brakeLightProgress; //Field offset: 0x68
	private bool _reverseLightIsOn; //Field offset: 0x6C
	private bool _lightIsOn; //Field offset: 0x6D
	private bool _flashlightsIsOn; //Field offset: 0x6E
	private bool _isInitialized; //Field offset: 0x6F

	public private List<LampGroup> BrakeLampMaterialMeshes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<Renderer> FlashLightMaterialMeshes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<LampGroup> FrontLampMaterialMeshes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<LampGroup> ReverseLampMaterialMeshes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<LampGroup> SideLampMaterialMeshes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static CarHeadlightsView() { }

	public CarHeadlightsView() { }

	private void Awake() { }

	private static void ClearLamps(List<LampGroup> lampGroups) { }

	[CompilerGenerated]
	public List<LampGroup> get_BrakeLampMaterialMeshes() { }

	[CompilerGenerated]
	public List<Renderer> get_FlashLightMaterialMeshes() { }

	[CompilerGenerated]
	public List<LampGroup> get_FrontLampMaterialMeshes() { }

	[CompilerGenerated]
	public List<LampGroup> get_ReverseLampMaterialMeshes() { }

	[CompilerGenerated]
	public List<LampGroup> get_SideLampMaterialMeshes() { }

	private static void InitLamps(List<LampGroup> lampGroups) { }

	private void OnDestroy() { }

	private void RefreshFlashLightMaterialInstance() { }

	private void ReInitializeEffectsProps() { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_BrakeLampMaterialMeshes(List<LampGroup> value) { }

	[CompilerGenerated]
	private void set_FlashLightMaterialMeshes(List<Renderer> value) { }

	[CompilerGenerated]
	private void set_FrontLampMaterialMeshes(List<LampGroup> value) { }

	[CompilerGenerated]
	private void set_ReverseLampMaterialMeshes(List<LampGroup> value) { }

	[CompilerGenerated]
	private void set_SideLampMaterialMeshes(List<LampGroup> value) { }

	public void SetBrakeLightIntensity(float progress) { }

	public void SetFlashLight(bool isOn, bool force) { }

	public void SetLightsOn(bool isOn, bool force) { }

	public void SetReverseLight(bool isOn, bool force) { }

	private void UpdateBrakeLampLight() { }

	private void UpdateFlashLight() { }

	private void UpdateFrontLampLight() { }

	private void UpdateLightIntensity() { }

	private void UpdateReverseLampLight() { }

	private void UpdateSideLampLight() { }

}

