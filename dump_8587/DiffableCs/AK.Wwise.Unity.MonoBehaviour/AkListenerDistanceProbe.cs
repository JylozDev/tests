//Type is in global namespace

[DefaultExecutionOrder(-10)]
[DisallowMultipleComponent]
[RequireComponent(typeof(AkAudioListener))]
public class AkListenerDistanceProbe : MonoBehaviour
{
	[Tooltip("Game object that is assigned as the distance probe for this listener.")]
	public AkGameObj distanceProbe; //Field offset: 0x20

	public AkListenerDistanceProbe() { }

	private void OnDisable() { }

	private void OnEnable() { }

}

