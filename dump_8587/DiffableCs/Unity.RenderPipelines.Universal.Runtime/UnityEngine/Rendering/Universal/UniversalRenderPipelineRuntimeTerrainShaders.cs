namespace UnityEngine.Rendering.Universal;

[CategoryInfo(Name = "R: Runtime Shaders", Order = 1000)]
[HideInInspector]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
public class UniversalRenderPipelineRuntimeTerrainShaders : IRenderPipelineResources, IRenderPipelineGraphicsSettings
{
	[HideInInspector]
	[SerializeField]
	private int m_Version; //Field offset: 0x10
	[ResourcePath("Shaders/Terrain/TerrainDetailLit.shader", SearchType::ProjectPath (0))]
	[SerializeField]
	private Shader m_TerrainDetailLit; //Field offset: 0x18
	[ResourcePath("Shaders/Terrain/WavingGrassBillboard.shader", SearchType::ProjectPath (0))]
	[SerializeField]
	private Shader m_TerrainDetailGrassBillboard; //Field offset: 0x20
	[ResourcePath("Shaders/Terrain/WavingGrass.shader", SearchType::ProjectPath (0))]
	[SerializeField]
	private Shader m_TerrainDetailGrass; //Field offset: 0x28

	public Shader terrainDetailGrassBillboardShader
	{
		 get { } //Length: 5
		 set { } //Length: 101
	}

	public Shader terrainDetailGrassShader
	{
		 get { } //Length: 5
		 set { } //Length: 101
	}

	public Shader terrainDetailLitShader
	{
		 get { } //Length: 5
		 set { } //Length: 101
	}

	private override bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		private get { } //Length: 124
	}

	public override int version
	{
		 get { } //Length: 95
	}

	public UniversalRenderPipelineRuntimeTerrainShaders() { }

	public Shader get_terrainDetailGrassBillboardShader() { }

	public Shader get_terrainDetailGrassShader() { }

	public Shader get_terrainDetailLitShader() { }

	public override int get_version() { }

	public void set_terrainDetailGrassBillboardShader(Shader value) { }

	public void set_terrainDetailGrassShader(Shader value) { }

	public void set_terrainDetailLitShader(Shader value) { }

	private override bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

}

