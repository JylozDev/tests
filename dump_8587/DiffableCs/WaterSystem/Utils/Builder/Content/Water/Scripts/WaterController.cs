namespace Utils.Builder.Content.Water.Scripts;

[ExecuteInEditMode]
public class WaterController : MonoBehaviour
{
	[SerializeField]
	private WaterSettings _settings; //Field offset: 0x20
	[SerializeField]
	private int _wavesCount; //Field offset: 0x28
	[SerializeField]
	private Vector4[] _wavesData; //Field offset: 0x30
	[SerializeField]
	private Material _material; //Field offset: 0x38
	[SerializeField]
	private Material _materialLod; //Field offset: 0x40
	[SerializeField]
	private Material _materialMinimalWaterQuality; //Field offset: 0x48
	[SerializeField]
	private Material _materialMinimalWaterQualityLod; //Field offset: 0x50
	[SerializeField]
	private WaterQuadTreeSettings _quadTreeSettings; //Field offset: 0x58
	[SerializeField]
	private WaterQuadTreeMeshes _meshes; //Field offset: 0x60
	[SerializeField]
	private WaterQuadTreeData _quadTreeData; //Field offset: 0x68
	[SerializeField]
	private WaterTopDownTexturesData _waterTopDownTexturesData; //Field offset: 0x70
	[SerializeField]
	private WaterFFTModuleSettings _waterFFTModuleSettings; //Field offset: 0x78
	private Texture2D _rampTexture0; //Field offset: 0x80
	private Texture2D _rampTexture1; //Field offset: 0x88
	private Nullable<WaterQualityPreset> _waterQualityPreset; //Field offset: 0x90
	private WaterQuadTreeRenderer _renderer; //Field offset: 0xA0
	private readonly HashSet<WaterFFTRendererFeature> _waterFFTRendererFeatures; //Field offset: 0xA8
	private FFTConfiguration _checkedFFTConfiguration; //Field offset: 0xB0
	private bool _isFFTSupported; //Field offset: 0xD8
	private int _currentCascadesNumberWaterFFT; //Field offset: 0xDC
	private int _currentAnisoLevelWaterFFT; //Field offset: 0xE0
	private bool _waterFFTInitialized; //Field offset: 0xE4
	private bool _depthNormalTextureIsAvailable; //Field offset: 0xE5

	public WaterQuadTreeSettings QuadTreeSettings
	{
		 get { } //Length: 5
	}

	public WaterTopDownTexturesData WaterTopDownTexturesData
	{
		 get { } //Length: 5
	}

	public WaterController() { }

	private void ChangeWaterQuality(string keywordToEnable) { }

	private void DisposeRenderer() { }

	private void GenerateColorRamp0() { }

	private void GenerateColorRamp1() { }

	public WaterQuadTreeSettings get_QuadTreeSettings() { }

	public WaterTopDownTexturesData get_WaterTopDownTexturesData() { }

	private bool IsFFTSupported(WaterFFTModuleSettings settings) { }

	private void LateUpdate() { }

	public void ManualUpdate(WaterQuadTreeQualitySettings quadTreeQualitySettings, WaterQualityPreset waterQualityPreset, bool depthNormalTextureIsAvailable) { }

	private bool NeedReInitializeWaterFFT(WaterFFTModuleSettings waterFFTModuleSettings) { }

	private void OnDisable() { }

	public void ReInitialize() { }

	public void SetMeshes(WaterQuadTreeMeshes meshes) { }

	public void SetQuadTreeData(WaterQuadTreeData quadTreeData) { }

	public void SetTopDownTextures(WaterTopDownTexturesData waterTopDownTexturesData) { }

	private void SetupWaves() { }

	private void SetWaterShaderUniforms() { }

	private void UpdateSettings(WaterQualityPreset waterQualityPreset) { }

}

