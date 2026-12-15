namespace UnityEngine.Rendering;

[CategoryInfo(Name = "Lighting", Order = 21)]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
public class URPReflectionProbeSettings : IRenderPipelineGraphicsSettings
{
	[HideInInspector]
	[SerializeField]
	private int version; //Field offset: 0x10
	[SerializeField]
	[Tooltip("Use ReflectionProbe rotation. Enabling this will improve the appearance of reflections when the ReflectionProbe isn't axis aligned, but may worsen performance on lower end platforms.")]
	private bool useReflectionProbeRotation; //Field offset: 0x14

	private override bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		private get { } //Length: 3
	}

	private override int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.version
	{
		private get { } //Length: 95
	}

	public bool UseReflectionProbeRotation
	{
		 get { } //Length: 5
	}

	public URPReflectionProbeSettings() { }

	public bool get_UseReflectionProbeRotation() { }

	private override bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

	private override int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_version() { }

}

