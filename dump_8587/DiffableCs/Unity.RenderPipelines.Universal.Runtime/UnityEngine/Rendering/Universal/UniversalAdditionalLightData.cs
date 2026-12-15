namespace UnityEngine.Rendering.Universal;

[DisallowMultipleComponent]
[RequireComponent(typeof(Light))]
public class UniversalAdditionalLightData : MonoBehaviour, ISerializationCallbackReceiver, IAdditionalData
{
	private enum Version : int
	{
		Initial = 0,
		RenderingLayers = 2,
		SoftShadowQuality = 3,
		RenderingLayersMask = 4,
		Count = 5,
	}

	public static readonly int AdditionalLightsShadowResolutionTierCustom; //Field offset: 0x0
	public static readonly int AdditionalLightsShadowResolutionTierLow; //Field offset: 0x4
	public static readonly int AdditionalLightsShadowResolutionTierMedium; //Field offset: 0x8
	public static readonly int AdditionalLightsShadowResolutionTierHigh; //Field offset: 0xC
	public static readonly int AdditionalLightsShadowDefaultResolutionTier; //Field offset: 0x10
	public static readonly int AdditionalLightsShadowDefaultCustomResolution; //Field offset: 0x14
	public static readonly int AdditionalLightsShadowMinimumResolution; //Field offset: 0x18
	[SerializeField]
	[Tooltip("Controls if light Shadow Bias parameters use pipeline settings.")]
	private bool m_UsePipelineSettings; //Field offset: 0x20
	private Light m_Light; //Field offset: 0x28
	[SerializeField]
	[Tooltip("Controls if light shadow resolution uses pipeline settings.")]
	private int m_AdditionalLightsShadowResolutionTier; //Field offset: 0x30
	[SerializeField]
	private bool m_CustomShadowLayers; //Field offset: 0x34
	[SerializeField]
	private Vector2 m_LightCookieSize; //Field offset: 0x38
	[SerializeField]
	private Vector2 m_LightCookieOffset; //Field offset: 0x40
	[SerializeField]
	private SoftShadowQuality m_SoftShadowQuality; //Field offset: 0x48
	[SerializeField]
	private RenderingLayerMask m_RenderingLayersMask; //Field offset: 0x4C
	[SerializeField]
	private RenderingLayerMask m_ShadowRenderingLayersMask; //Field offset: 0x50
	[SerializeField]
	private Version m_Version; //Field offset: 0x54
	[Obsolete("This is obsolete, please use m_RenderingLayerMask instead. #from(2023.1)")]
	[SerializeField]
	private LightLayerEnum m_LightLayerMask; //Field offset: 0x58
	[Obsolete("This is obsolete, please use m_RenderingLayerMask instead. #from(2023.1)")]
	[SerializeField]
	private LightLayerEnum m_ShadowLayerMask; //Field offset: 0x5C
	[Obsolete("This is obsolete, please use m_RenderingLayersMask instead. #from(6000.2)")]
	[SerializeField]
	private uint m_RenderingLayers; //Field offset: 0x60
	[Obsolete("This is obsolete, please use renderingLayersMask instead. #from(6000.2)")]
	[SerializeField]
	private uint m_ShadowRenderingLayers; //Field offset: 0x64

	public int additionalLightsShadowResolutionTier
	{
		 get { } //Length: 4
	}

	public bool customShadowLayers
	{
		 get { } //Length: 5
		 set { } //Length: 16
	}

	internal Light light
	{
		internal get { } //Length: 126
	}

	[Tooltip("Controls the offset of the cookie mask currently assigned to the light.")]
	public Vector2 lightCookieOffset
	{
		 get { } //Length: 19
		 set { } //Length: 5
	}

	[Tooltip("Controls the size of the cookie mask currently assigned to the light.")]
	public Vector2 lightCookieSize
	{
		 get { } //Length: 19
		 set { } //Length: 5
	}

	[Obsolete("This is obsolete, please use renderingLayerMask instead. #from(2023.1) #breakingFrom(2023.1)", True)]
	public LightLayerEnum lightLayerMask
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public RenderingLayerMask renderingLayers
	{
		 get { } //Length: 4
		 set { } //Length: 125
	}

	[Obsolete("This is obsolete, please use shadowRenderingLayerMask instead. #from(2023.1) #breakingFrom(2023.1)", True)]
	public LightLayerEnum shadowLayerMask
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public RenderingLayerMask shadowRenderingLayers
	{
		 get { } //Length: 4
		 set { } //Length: 123
	}

	[Tooltip("Controls the filtering quality of soft shadows. Higher quality has lower performance.")]
	public SoftShadowQuality softShadowQuality
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public bool usePipelineSettings
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	private static UniversalAdditionalLightData() { }

	public UniversalAdditionalLightData() { }

	public int get_additionalLightsShadowResolutionTier() { }

	public bool get_customShadowLayers() { }

	internal Light get_light() { }

	public Vector2 get_lightCookieOffset() { }

	public Vector2 get_lightCookieSize() { }

	public LightLayerEnum get_lightLayerMask() { }

	public RenderingLayerMask get_renderingLayers() { }

	public LightLayerEnum get_shadowLayerMask() { }

	public RenderingLayerMask get_shadowRenderingLayers() { }

	public SoftShadowQuality get_softShadowQuality() { }

	public bool get_usePipelineSettings() { }

	public void set_customShadowLayers(bool value) { }

	public void set_lightCookieOffset(Vector2 value) { }

	public void set_lightCookieSize(Vector2 value) { }

	public void set_lightLayerMask(LightLayerEnum value) { }

	public void set_renderingLayers(RenderingLayerMask value) { }

	public void set_shadowLayerMask(LightLayerEnum value) { }

	public void set_shadowRenderingLayers(RenderingLayerMask value) { }

	public void set_softShadowQuality(SoftShadowQuality value) { }

	public void set_usePipelineSettings(bool value) { }

	private void SyncLightAndShadowLayers() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

