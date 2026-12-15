namespace Game.Rendering.BlindedEffect;

public class BlindedRendererFeature : ScriptableRendererFeature, ISerializationCallbackReceiver
{
	[SerializeField]
	public BlindingSettings _settings; //Field offset: 0x20
	private BlindedPass _pass; //Field offset: 0x28
	private Material _blindingMaterial; //Field offset: 0x30

	public BlindedRendererFeature() { }

	public virtual void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData) { }

	public virtual void Create() { }

	protected virtual void Dispose(bool disposing) { }

	private bool ShouldDrawEffect(in RenderingData renderingData) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	private bool ValidateParameters(float blindedOpacity) { }

}

