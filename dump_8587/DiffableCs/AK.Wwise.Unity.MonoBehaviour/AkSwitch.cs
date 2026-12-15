//Type is in global namespace

[AddComponentMenu("Wwise/AkSwitch")]
[DefaultExecutionOrder(-10)]
[ExecuteInEditMode]
public class AkSwitch : AkDragDropTriggerHandler
{
	public Switch data; //Field offset: 0x38
	[FormerlySerializedAs("valueID")]
	[HideInInspector]
	[SerializeField]
	private int valueIdInternal; //Field offset: 0x40
	[FormerlySerializedAs("groupID")]
	[HideInInspector]
	[SerializeField]
	private int groupIdInternal; //Field offset: 0x44
	[FormerlySerializedAs("valueGuid")]
	[HideInInspector]
	[SerializeField]
	private Byte[] valueGuidInternal; //Field offset: 0x48
	[FormerlySerializedAs("groupGuid")]
	[HideInInspector]
	[SerializeField]
	private Byte[] groupGuidInternal; //Field offset: 0x50

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public Byte[] groupGuid
	{
		 get { } //Length: 161
	}

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public int groupID
	{
		 get { } //Length: 21
	}

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public Byte[] valueGuid
	{
		 get { } //Length: 173
	}

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public int valueID
	{
		 get { } //Length: 21
	}

	protected virtual BaseType WwiseType
	{
		 get { } //Length: 5
	}

	public AkSwitch() { }

	protected virtual void Awake() { }

	public Byte[] get_groupGuid() { }

	public int get_groupID() { }

	public Byte[] get_valueGuid() { }

	public int get_valueID() { }

	protected virtual BaseType get_WwiseType() { }

	public virtual void HandleEvent(GameObject in_gameObject) { }

}

