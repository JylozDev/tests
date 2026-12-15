namespace UnityEngine.Rendering.Universal;

[CategoryInfo(Name = "Render Graph", Order = 50)]
[ElementInfo(Order = -10)]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
public class RenderGraphSettings : IRenderPipelineGraphicsSettings
{
	public enum Version : int
	{
		Initial = 0,
	}

	[HideInInspector]
	[SerializeField]
	private Version m_Version; //Field offset: 0x10
	[RecreatePipelineOnChange]
	[SerializeField]
	[Tooltip("When enabled, URP does not use the Render Graph API to construct and execute the frame. Use this option only for compatibility purposes.")]
	private bool m_EnableRenderCompatibilityMode; //Field offset: 0x14

	public bool enableRenderCompatibilityMode
	{
		 get { } //Length: 3
		[Obsolete("Compatibility Mode is being removed. This setter is not accessible without the define URP_COMPATIBILITY_MODE. #from(6000.3) #breakingFrom(6000.3)", True)]
		 set { } //Length: 3
	}

	private override bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		private get { } //Length: 3
	}

	public override int version
	{
		 get { } //Length: 95
	}

	public RenderGraphSettings() { }

	public bool get_enableRenderCompatibilityMode() { }

	public override int get_version() { }

	[Obsolete("Compatibility Mode is being removed. This setter is not accessible without the define URP_COMPATIBILITY_MODE. #from(6000.3) #breakingFrom(6000.3)", True)]
	public void set_enableRenderCompatibilityMode(bool value) { }

	internal void SetCompatibilityModeFromUpgrade(bool value) { }

	private override bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

}

