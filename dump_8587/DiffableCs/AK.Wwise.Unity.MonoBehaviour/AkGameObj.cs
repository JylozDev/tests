//Type is in global namespace

[AddComponentMenu("Wwise/AkGameObj")]
[DefaultExecutionOrder(-25)]
[DisallowMultipleComponent]
[ExecuteInEditMode]
public class AkGameObj : MonoBehaviour
{
	private const int AK_NUM_LISTENERS = 8; //Field offset: 0x0
	[SerializeField]
	private AkGameObjListenerList m_listeners; //Field offset: 0x20
	public bool isEnvironmentAware; //Field offset: 0x28
	[SerializeField]
	private bool isStaticObject; //Field offset: 0x29
	private Collider m_Collider; //Field offset: 0x30
	private AkGameObjEnvironmentData m_envData; //Field offset: 0x38
	private AkGameObjPositionData m_posData; //Field offset: 0x40
	public bool usePositionOffsetData; //Field offset: 0x48
	public AkGameObjPositionOffsetData m_positionOffsetData; //Field offset: 0x50
	[SerializeField]
	private float scalingFactor; //Field offset: 0x58
	private bool isRegistered; //Field offset: 0x5C
	[HideInInspector]
	[SerializeField]
	private AkGameObjPosOffsetData m_posOffsetData; //Field offset: 0x60
	[HideInInspector]
	[SerializeField]
	private int listenerMask; //Field offset: 0x68

	public bool IsUsingDefaultListeners
	{
		 get { } //Length: 27
	}

	public List<AkAudioListener> ListenerList
	{
		 get { } //Length: 27
	}

	public float ScalingFactor
	{
		 get { } //Length: 6
		 set { } //Length: 166
	}

	public AkGameObj() { }

	internal void AddListener(AkAudioListener listener) { }

	private void Awake() { }

	public bool GameObjIsRegistered() { }

	public bool get_IsUsingDefaultListeners() { }

	public List<AkAudioListener> get_ListenerList() { }

	public float get_ScalingFactor() { }

	public override Vector3 GetForward() { }

	public override Vector3 GetPosition() { }

	public override Vector3 GetUpward() { }

	private void OnDestroy() { }

	private void OnEnable() { }

	private void OnTriggerEnter(Collider other) { }

	private void OnTriggerExit(Collider other) { }

	public AKRESULT Register() { }

	private void RegisterGameObject() { }

	internal void RemoveListener(AkAudioListener listener) { }

	public void set_ScalingFactor(float value) { }

	private void SetPosition() { }

	public AKRESULT Unregister() { }

	private void UnregisterGameObject() { }

	private void Update() { }

}

