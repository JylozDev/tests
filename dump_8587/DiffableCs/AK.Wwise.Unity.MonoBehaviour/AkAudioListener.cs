//Type is in global namespace

[AddComponentMenu("Wwise/AkAudioListener")]
[DefaultExecutionOrder(-50)]
[DisallowMultipleComponent]
[RequireComponent(typeof(AkGameObj))]
public class AkAudioListener : MonoBehaviour
{
	internal class BaseListenerList
	{
		private readonly List<UInt64> listenerIdList; //Field offset: 0x10
		private readonly List<AkAudioListener> listenerList; //Field offset: 0x18

		public List<AkAudioListener> ListenerList
		{
			 get { } //Length: 5
		}

		public BaseListenerList() { }

		public override bool Add(AkAudioListener listener) { }

		public List<AkAudioListener> get_ListenerList() { }

		public UInt64[] GetListenerIds() { }

		public override bool Remove(AkAudioListener listener) { }

	}

	internal class DefaultListenerList : BaseListenerList
	{

		public DefaultListenerList() { }

		public virtual bool Add(AkAudioListener listener) { }

		public virtual bool Remove(AkAudioListener listener) { }

	}

	private static readonly DefaultListenerList defaultListeners; //Field offset: 0x0
	private ulong akGameObjectID; //Field offset: 0x20
	private List<AkGameObj> EmittersToStartListeningTo; //Field offset: 0x28
	private List<AkGameObj> EmittersToStopListeningTo; //Field offset: 0x30
	public bool isDefaultListener; //Field offset: 0x38
	[SerializeField]
	public bool bOverrideScalingFactor; //Field offset: 0x39
	[SerializeField]
	private float scalingFactor; //Field offset: 0x3C
	[SerializeField]
	public int listenerId; //Field offset: 0x40

	public static DefaultListenerList DefaultListeners
	{
		 get { } //Length: 78
	}

	public float ScalingFactor
	{
		 get { } //Length: 176
		 set { } //Length: 20
	}

	private static AkAudioListener() { }

	public AkAudioListener() { }

	private void Awake() { }

	public static DefaultListenerList get_DefaultListeners() { }

	public float get_ScalingFactor() { }

	public ulong GetAkGameObjectID() { }

	public void Migrate14() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_ScalingFactor(float value) { }

	public void SetIsDefaultListener(bool isDefault) { }

	public void StartListeningToEmitter(AkGameObj emitter) { }

	public void StopListeningToEmitter(AkGameObj emitter) { }

	private void Update() { }

}

