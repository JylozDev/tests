//Type is in global namespace

[AddComponentMenu("Wwise/AkEvent")]
[ExecuteInEditMode]
[RequireComponent(typeof(AkGameObj))]
public class AkEvent : AkDragDropTriggerHandler
{
	internal class CallbackData
	{
		public CallbackFlags Flags; //Field offset: 0x10
		public string FunctionName; //Field offset: 0x18
		public GameObject GameObject; //Field offset: 0x20

		public CallbackData() { }

		public void CallFunction(AkEventCallbackMsg eventCallbackMsg) { }

	}

	internal enum LoopMode : int
	{
		None = 0,
		Loop = 1,
		LoopRandom = 2,
	}

	public AkActionOnEventType actionOnEventType; //Field offset: 0x38
	public AkCurveInterpolation curveInterpolation; //Field offset: 0x3C
	[Tooltip("Enables additional options to reuse existing events.  Use it to transform a Play event into a Stop event without having to define one in the Wwise Project.")]
	public bool enableActionOnEvent; //Field offset: 0x40
	public Event data; //Field offset: 0x48
	private GameObject otherGameObject; //Field offset: 0x50
	[Tooltip("Subscribe to Event callbacks with a custom handler.")]
	public bool useCallbacks; //Field offset: 0x58
	[FormerlySerializedAs("stopSoundOnDestroy")]
	[Tooltip("Whether to automatically stop the event when the GameObject is disabled.")]
	public bool stopSoundOnDisable; //Field offset: 0x59
	public List<CallbackData> Callbacks; //Field offset: 0x60
	public GameObject soundEmitterObject; //Field offset: 0x68
	public float transitionDuration; //Field offset: 0x70
	private AkEventCallbackMsg EventCallbackMsg; //Field offset: 0x78
	[FormerlySerializedAs("eventID")]
	[HideInInspector]
	[SerializeField]
	private int eventIdInternal; //Field offset: 0x80
	[FormerlySerializedAs("valueGuid")]
	[HideInInspector]
	[SerializeField]
	private Byte[] valueGuidInternal; //Field offset: 0x88
	[FormerlySerializedAs("m_callbackData")]
	[HideInInspector]
	[SerializeField]
	private AkEventCallbackData m_callbackDataInternal; //Field offset: 0x90

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.2 and will be removed in a future release.")]
	public int eventID
	{
		 get { } //Length: 21
	}

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public AkEventCallbackData m_callbackData
	{
		 get { } //Length: 8
	}

	public uint playingId
	{
		 get { } //Length: 26
	}

	[Obsolete("This property will be removed in a future release. Use stopSoundOnDisable instead.")]
	public bool stopSoundOnDestroy
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public Byte[] valueGuid
	{
		 get { } //Length: 173
	}

	protected virtual BaseType WwiseType
	{
		 get { } //Length: 5
	}

	public AkEvent() { }

	protected virtual void Awake() { }

	private void Callback(object in_cookie, AkCallbackType in_type, AkCallbackInfo in_info) { }

	public int get_eventID() { }

	public AkEventCallbackData get_m_callbackData() { }

	public uint get_playingId() { }

	public bool get_stopSoundOnDestroy() { }

	public Byte[] get_valueGuid() { }

	protected virtual BaseType get_WwiseType() { }

	public virtual void HandleEvent(GameObject in_gameObject) { }

	protected void OnDisable() { }

	public void set_stopSoundOnDestroy(bool value) { }

	protected virtual void Start() { }

	public void Stop(int _transitionDuration) { }

	public void Stop(int _transitionDuration, AkCurveInterpolation _curveInterpolation) { }

}

