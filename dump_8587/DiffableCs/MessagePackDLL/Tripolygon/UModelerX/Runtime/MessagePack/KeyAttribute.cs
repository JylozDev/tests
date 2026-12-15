namespace Tripolygon.UModelerX.Runtime.MessagePack;

[AttributeUsage(384, AllowMultiple = False, Inherited = True)]
public class KeyAttribute : Attribute
{
	[CompilerGenerated]
	private Nullable<Int32> <IntKey>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <StringKey>k__BackingField; //Field offset: 0x18

	public private Nullable<Int32> IntKey
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private string StringKey
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public KeyAttribute(int x) { }

	public KeyAttribute(string x) { }

	[CompilerGenerated]
	public Nullable<Int32> get_IntKey() { }

	[CompilerGenerated]
	public string get_StringKey() { }

	[CompilerGenerated]
	private void set_IntKey(Nullable<Int32> value) { }

	[CompilerGenerated]
	private void set_StringKey(string value) { }

}

