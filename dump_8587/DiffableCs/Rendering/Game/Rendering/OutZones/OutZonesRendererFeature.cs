namespace Game.Rendering.OutZones;

public class OutZonesRendererFeature : ScriptableRendererFeature
{
	private static readonly int _playerPositionWsId; //Field offset: 0x0
	private OutZonesVolumeComponent _volumeComponent; //Field offset: 0x20
	private OutZonesRenderPass _outZonesRenderPass; //Field offset: 0x28

	private static OutZonesRendererFeature() { }

	public OutZonesRendererFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

	private float2 GetObserverXZ() { }

}

