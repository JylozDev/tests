namespace UnityEngine.Rendering.Universal;

[CategoryInfo(Name = "R: On Tile Post Process Resources", Order = 1000)]
[HideInInspector]
[SupportedOnRenderPipeline(typeof(UniversalRenderPipelineAsset))]
internal class OnTilePostProcessResource : IRenderPipelineResources, IRenderPipelineGraphicsSettings
{
	[HideInInspector]
	[SerializeField]
	private int m_Version; //Field offset: 0x10
	[ResourcePath("Runtime/RendererFeatures/OnTileUberPost.shader", SearchType::ProjectPath (0))]
	[SerializeField]
	private Shader m_UberPostShader; //Field offset: 0x18

	public Shader uberPostShader
	{
		 get { } //Length: 5
		 set { } //Length: 101
	}

	private override bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		private get { } //Length: 3
	}

	public override int version
	{
		 get { } //Length: 95
	}

	public OnTilePostProcessResource() { }

	public Shader get_uberPostShader() { }

	public override int get_version() { }

	public void set_uberPostShader(Shader value) { }

	private override bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

}

