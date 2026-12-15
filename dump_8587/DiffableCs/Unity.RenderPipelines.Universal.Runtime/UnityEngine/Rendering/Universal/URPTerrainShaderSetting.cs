namespace UnityEngine.Rendering.Universal;

[CategoryInfo(Name = "Terrain Shader Inclusion Settings", Order = 50)]
[ElementInfo(Order = 10)]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
public class URPTerrainShaderSetting : IRenderPipelineGraphicsSettings
{
	public enum Version : int
	{
		Initial = 0,
	}

	[HideInInspector]
	[SerializeField]
	private Version m_Version; //Field offset: 0x10
	[SerializeField]
	[Tooltip("Include terrain shaders in build even if not referenced.")]
	private bool m_IncludeTerrainShaders; //Field offset: 0x14

	public bool includeTerrainShaders
	{
		 get { } //Length: 5
		 set { } //Length: 102
	}

	public override int version
	{
		 get { } //Length: 95
	}

	public URPTerrainShaderSetting() { }

	public bool get_includeTerrainShaders() { }

	public override int get_version() { }

	public void set_includeTerrainShaders(bool value) { }

}

