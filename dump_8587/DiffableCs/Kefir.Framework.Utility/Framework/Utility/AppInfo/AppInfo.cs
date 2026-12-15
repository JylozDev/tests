namespace Framework.Utility.AppInfo;

[Nullable(0)]
[NullableContext(1)]
public class AppInfo : IEquatable<AppInfo>
{
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Process>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Version>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <Environment>k__BackingField; //Field offset: 0x28

	public string Environment
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int Process
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Version
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public AppInfo(string Name, int Process, string Version, string Environment) { }

	[CompilerGenerated]
	protected AppInfo(AppInfo original) { }

	[CompilerGenerated]
	public override AppInfo <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string Name, out int Process, out string Version, out string Environment) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(AppInfo other) { }

	[CompilerGenerated]
	public string get_Environment() { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public int get_Process() { }

	[CompilerGenerated]
	public string get_Version() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(AppInfo left, AppInfo right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(AppInfo left, AppInfo right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Environment(string value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_Process(int value) { }

	[CompilerGenerated]
	public void set_Version(string value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

