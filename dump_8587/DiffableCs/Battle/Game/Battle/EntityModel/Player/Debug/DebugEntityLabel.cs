namespace Game.Battle.EntityModel.Player.Debug;

public class DebugEntityLabel
{
	[CompilerGenerated]
	private readonly DebugEntityLabelCategory <Category>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Title>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly List<String> <Lines>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly List<Int32> <Ids>k__BackingField; //Field offset: 0x38

	public DebugEntityLabelCategory Category
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public List<Int32> Ids
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public List<String> Lines
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public string Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DebugEntityLabel(DebugEntityLabelCategory category, string title, Vector3 position) { }

	[CompilerGenerated]
	public DebugEntityLabelCategory get_Category() { }

	[CompilerGenerated]
	public List<Int32> get_Ids() { }

	[CompilerGenerated]
	public List<String> get_Lines() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public string get_Title() { }

	public DebugEntityLabel Id(string name, int id) { }

	public DebugEntityLabel Text(string name, string value) { }

}

