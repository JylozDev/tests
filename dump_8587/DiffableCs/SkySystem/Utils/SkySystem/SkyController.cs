namespace Utils.SkySystem;

[ExecuteInEditMode]
public class SkyController : MonoBehaviour
{
	private static readonly int _customMainLightWorldToLight; //Field offset: 0x0
	private static readonly Matrix4x4 _directionalLightProjection; //Field offset: 0x4
	[SerializeField]
	public SkySettings Settings; //Field offset: 0x20
	[SerializeField]
	public Transform LightTransform; //Field offset: 0x28
	[SerializeField]
	public Light MainLight; //Field offset: 0x30
	[SerializeField]
	public bool EnableFogInEditor; //Field offset: 0x38
	[SerializeField]
	public Light[] AdditionalLights; //Field offset: 0x40
	private UniversalAdditionalLightData _mainLightUniversalAdditionalLightData; //Field offset: 0x48
	private Camera _camera; //Field offset: 0x50
	private AmbientMode _previousAmbientMode; //Field offset: 0x58
	private float _scrollFactor; //Field offset: 0x5C
	private Texture2D _sunGlowGradientTexture; //Field offset: 0x60
	private bool _lightBakingInProcess; //Field offset: 0x68

	public bool LightBakingInProcess
	{
		 get { } //Length: 5
		 set { } //Length: 21
	}

	private static SkyController() { }

	public SkyController() { }

	public bool get_LightBakingInProcess() { }

	private void GetLightUVScaleOffset(UniversalAdditionalLightData additionalLightData, out Matrix4x4 uvScaleMatrix, out Matrix4x4 uvOffsetMatrix) { }

	private void OnDisable() { }

	private float RayOriginTerm(float density, float heightFalloff, float heightOffset, Camera cam) { }

	public void set_LightBakingInProcess(bool value) { }

	private void SetBakedAmbientLight() { }

	public void SetMainLightActive(bool isActive) { }

	public void Update() { }

	private void UpdateAmbientLight() { }

	private void UpdateCharacterSecondLight() { }

	private void UpdateFog() { }

	private void UpdateMainLightCookie() { }

	private void UpdateReflections() { }

	private void UpdateSkybox() { }

	public void UpdateSunGlowGradientTexture() { }

}

