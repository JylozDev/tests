namespace UnityEngine.Rendering;

[CategoryInfo(Name = "Lighting", Order = 20)]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
public class LightmapSamplingSettings : IRenderPipelineGraphicsSettings
{
	[HideInInspector]
	[SerializeField]
	private int m_Version; //Field offset: 0x10
	[SerializeField]
	[Tooltip("Use Bicubic Lightmap Sampling. Enabling this will improve the appearance of lightmaps, but may worsen performance on lower end platforms.")]
	private bool m_UseBicubicLightmapSampling; //Field offset: 0x14

	private override bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		private get { } //Length: 3
	}

	private override int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.version
	{
		private get { } //Length: 95
	}

	public bool useBicubicLightmapSampling
	{
		 get { } //Length: 5
		 set { } //Length: 102
	}

	public LightmapSamplingSettings() { }

	public bool get_useBicubicLightmapSampling() { }

	public void set_useBicubicLightmapSampling(bool value) { }

	private override bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

	private override int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_version() { }

}

