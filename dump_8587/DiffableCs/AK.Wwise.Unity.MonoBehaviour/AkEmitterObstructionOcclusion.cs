//Type is in global namespace

[AddComponentMenu("Wwise/AkEmitterObstructionOcclusion")]
[RequireComponent(typeof(AkGameObj))]
public class AkEmitterObstructionOcclusion : AkObstructionOcclusion
{
	private AkGameObj m_gameObj; //Field offset: 0x50

	public AkEmitterObstructionOcclusion() { }

	private void Awake() { }

	protected virtual void SetObstructionOcclusion(KeyValuePair<AkAudioListener, ObstructionOcclusionValue> ObsOccPair) { }

	protected virtual void UpdateCurrentListenerList() { }

}

