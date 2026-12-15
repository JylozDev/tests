//Type is in global namespace

public abstract class AkObstructionOcclusion : MonoBehaviour
{
	internal class ObstructionOcclusionValue
	{
		public float currentValue; //Field offset: 0x10
		public float targetValue; //Field offset: 0x14

		public ObstructionOcclusionValue() { }

		public bool Update(float fadeRate) { }

	}

	private readonly List<AkAudioListener> listenersToRemove; //Field offset: 0x20
	protected readonly List<AkAudioListener> currentListenerList; //Field offset: 0x28
	private readonly Dictionary<AkAudioListener, ObstructionOcclusionValue> ObstructionOcclusionValues; //Field offset: 0x30
	protected float fadeRate; //Field offset: 0x38
	[Tooltip("Fade time in seconds")]
	public float fadeTime; //Field offset: 0x3C
	[Tooltip("Layers of obstructers/occluders")]
	public LayerMask LayerMask; //Field offset: 0x40
	[Tooltip("Maximum distance to perform the obstruction/occlusion. Negative values mean infinite")]
	public float maxDistance; //Field offset: 0x44
	[Tooltip("The number of seconds between raycasts")]
	public float refreshInterval; //Field offset: 0x48
	private float refreshTime; //Field offset: 0x4C

	protected AkObstructionOcclusion() { }

	private void CastRays() { }

	protected void InitIntervalsAndFadeRates() { }

	protected abstract void SetObstructionOcclusion(KeyValuePair<AkAudioListener, ObstructionOcclusionValue> ObsOccPair) { }

	private void Update() { }

	protected abstract void UpdateCurrentListenerList() { }

	private void UpdateObstructionOcclusionValues() { }

}

