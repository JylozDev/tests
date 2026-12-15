namespace AK.Wwise;

public abstract class BaseGroupType : BaseType
{
	[FormerlySerializedAs("groupID")]
	[HideInInspector]
	[SerializeField]
	private int groupIdInternal; //Field offset: 0x28
	[FormerlySerializedAs("groupGuid")]
	[HideInInspector]
	[SerializeField]
	private Byte[] groupGuidInternal; //Field offset: 0x30

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public Byte[] groupGuid
	{
		 get { } //Length: 239
	}

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.2 and will be removed in a future release.")]
	public int groupID
	{
		 get { } //Length: 7
	}

	public uint GroupId
	{
		 get { } //Length: 136
	}

	public WwiseObjectReference GroupWwiseObjectReference
	{
		 get { } //Length: 218
	}

	public abstract WwiseObjectType WwiseObjectGroupType
	{
		 get { } //Length: 0
	}

	protected BaseGroupType() { }

	public Byte[] get_groupGuid() { }

	public int get_groupID() { }

	public uint get_GroupId() { }

	public WwiseObjectReference get_GroupWwiseObjectReference() { }

	public abstract WwiseObjectType get_WwiseObjectGroupType() { }

	public virtual bool IsValid() { }

}

