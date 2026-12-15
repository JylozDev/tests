namespace WorldAO;

public class WorldAORendererFeature : ScriptableRendererFeature
{
	internal class Settings
	{
		public Shader WorldAOShader; //Field offset: 0x10
		public int TextureSize; //Field offset: 0x18

		public Settings() { }

	}

	[SerializeField]
	private Settings _settings; //Field offset: 0x20
	private WorldAORenderGeometryRenderPass _renderGeometryPass; //Field offset: 0x28
	private WorldAOCombineWithSSAORenderPass _combineWithSSAOPass; //Field offset: 0x30
	private WorldAODisablePass _disablePass; //Field offset: 0x38
	private Material _material; //Field offset: 0x40
	private WorldAOVolumeComponent _volumeComponent; //Field offset: 0x48
	private bool _needToUpdateTopDownDepth; //Field offset: 0x50

	public WorldAORendererFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

	protected virtual void Dispose(bool disposing) { }

	public void RequestUpdateOfTopDownDepth() { }

}

