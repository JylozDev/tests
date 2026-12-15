namespace Game.Rendering.SmokeScreenEffect;

public class SmokeScreenFeature : ScriptableRendererFeature, ISerializationCallbackReceiver
{
	[SerializeField]
	private SmokeScreenSettings _settings; //Field offset: 0x20
	private Material _smokeScreenMaterial; //Field offset: 0x28
	private SmokeScreenPass _smokeScreenPass; //Field offset: 0x30

	public SmokeScreenFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

	protected virtual void Dispose(bool disposing) { }

	private bool ShouldDrawEffect(in RenderingData renderingData) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	private bool ValidateParameters(float smokeAlpha) { }

}

