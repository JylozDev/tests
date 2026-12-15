//Type is in global namespace

[AddComponentMenu("Wwise/AkBank")]
[DefaultExecutionOrder(-75)]
[ExecuteInEditMode]
public class AkBank : AkTriggerHandler
{
	public Bank data; //Field offset: 0x38
	public bool decodeBank; //Field offset: 0x40
	public bool overrideLoadSetting; //Field offset: 0x41
	public bool loadAsynchronous; //Field offset: 0x42
	public bool saveDecodedBank; //Field offset: 0x43
	public List<Int32> unloadTriggerList; //Field offset: 0x48
	[FormerlySerializedAs("bankName")]
	[HideInInspector]
	[SerializeField]
	private string bankNameInternal; //Field offset: 0x50
	[FormerlySerializedAs("valueGuid")]
	[HideInInspector]
	[SerializeField]
	private Byte[] valueGuidInternal; //Field offset: 0x58

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public string bankName
	{
		 get { } //Length: 49
	}

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public Byte[] valueGuid
	{
		 get { } //Length: 173
	}

	public AkBank() { }

	protected virtual void Awake() { }

	public string get_bankName() { }

	public Byte[] get_valueGuid() { }

	public virtual void HandleEvent(GameObject in_gameObject) { }

	private void HandleEvent() { }

	protected virtual void OnDestroy() { }

	protected virtual void Start() { }

	public void UnloadBank(GameObject in_gameObject) { }

}

