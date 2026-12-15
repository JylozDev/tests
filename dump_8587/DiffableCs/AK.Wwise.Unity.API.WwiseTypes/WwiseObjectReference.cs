//Type is in global namespace

public abstract class WwiseObjectReference : ScriptableObject
{
	[AkShowOnly]
	[SerializeField]
	private string objectName; //Field offset: 0x18
	[AkShowOnly]
	[SerializeField]
	private uint id; //Field offset: 0x20
	[AkShowOnly]
	[SerializeField]
	private string guid; //Field offset: 0x28

	public override string DisplayName
	{
		 get { } //Length: 5
	}

	public Guid Guid
	{
		 get { } //Length: 128
	}

	public uint Id
	{
		 get { } //Length: 4
	}

	public string ObjectName
	{
		 get { } //Length: 5
	}

	public abstract WwiseObjectType WwiseObjectType
	{
		 get { } //Length: 0
	}

	protected WwiseObjectReference() { }

	public override string get_DisplayName() { }

	public Guid get_Guid() { }

	public uint get_Id() { }

	public string get_ObjectName() { }

	public abstract WwiseObjectType get_WwiseObjectType() { }

}

