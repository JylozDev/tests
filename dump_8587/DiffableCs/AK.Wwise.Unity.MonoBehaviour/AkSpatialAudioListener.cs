//Type is in global namespace

[AddComponentMenu("Wwise/Spatial Audio/AkSpatialAudioListener")]
[DisallowMultipleComponent]
[RequireComponent(typeof(AkAudioListener))]
[RequireComponent(typeof(AkRoomAwareObject))]
public class AkSpatialAudioListener : MonoBehaviour
{
	internal class SpatialAudioListenerList
	{
		private readonly List<AkSpatialAudioListener> listenerList; //Field offset: 0x10

		public List<AkSpatialAudioListener> ListenerList
		{
			 get { } //Length: 5
		}

		public SpatialAudioListenerList() { }

		public bool Add(AkSpatialAudioListener listener) { }

		public List<AkSpatialAudioListener> get_ListenerList() { }

		private void Refresh() { }

		public bool Remove(AkSpatialAudioListener listener) { }

	}

	private static AkSpatialAudioListener s_SpatialAudioListener; //Field offset: 0x0
	private static readonly SpatialAudioListenerList spatialAudioListeners; //Field offset: 0x8
	private AkAudioListener AkAudioListener; //Field offset: 0x20

	public static SpatialAudioListenerList SpatialAudioListeners
	{
		 get { } //Length: 79
	}

	public static AkAudioListener TheSpatialAudioListener
	{
		 get { } //Length: 194
	}

	private static AkSpatialAudioListener() { }

	public AkSpatialAudioListener() { }

	private void Awake() { }

	public static SpatialAudioListenerList get_SpatialAudioListeners() { }

	public static AkAudioListener get_TheSpatialAudioListener() { }

	private void OnDisable() { }

	private void OnEnable() { }

}

