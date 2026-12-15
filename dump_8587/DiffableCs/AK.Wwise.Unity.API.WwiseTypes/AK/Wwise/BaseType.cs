namespace AK.Wwise;

public abstract class BaseType
{
	private readonly Int32[] _hashCodes; //Field offset: 0x10
	[FormerlySerializedAs("ID")]
	[HideInInspector]
	[SerializeField]
	private int idInternal; //Field offset: 0x18
	[FormerlySerializedAs("valueGuid")]
	[HideInInspector]
	[SerializeField]
	private Byte[] valueGuidInternal; //Field offset: 0x20

	public uint Id
	{
		 get { } //Length: 81
	}

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.2 and will be removed in a future release.")]
	public int ID
	{
		 get { } //Length: 81
	}

	public static uint InvalidId
	{
		 get { } //Length: 3
	}

	public override string Name
	{
		 get { } //Length: 115
	}

	public abstract WwiseObjectReference ObjectReference
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public Byte[] valueGuid
	{
		 get { } //Length: 239
	}

	public abstract WwiseObjectType WwiseObjectType
	{
		 get { } //Length: 0
	}

	protected BaseType() { }

	public static int CombineHashCodes(Int32[] hashCodes) { }

	public uint get_Id() { }

	public int get_ID() { }

	public static uint get_InvalidId() { }

	public override string get_Name() { }

	public abstract WwiseObjectReference get_ObjectReference() { }

	public Byte[] get_valueGuid() { }

	public abstract WwiseObjectType get_WwiseObjectType() { }

	public virtual int GetHashCode() { }

	public override bool IsValid() { }

	public abstract void set_ObjectReference(WwiseObjectReference value) { }

	public virtual string ToString() { }

	public bool Validate() { }

	protected void Verify(AKRESULT result) { }

}

