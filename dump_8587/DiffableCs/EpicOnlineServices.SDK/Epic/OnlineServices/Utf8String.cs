namespace Epic.OnlineServices;

[DebuggerDisplay("{ToString()}")]
[DefaultMember("Item")]
public sealed class Utf8String
{
	public static Utf8String EmptyString; //Field offset: 0x0
	[CompilerGenerated]
	private int <Length>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Byte[] <Bytes>k__BackingField; //Field offset: 0x18

	public private Byte[] Bytes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public byte Item
	{
		 get { } //Length: 44
		 set { } //Length: 43
	}

	public private int Length
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		private set { } //Length: 4
	}

	private string Utf16
	{
		private get { } //Length: 314
		private set { } //Length: 222
	}

	private static Utf8String() { }

	public Utf8String(string value) { }

	public Utf8String(Byte[] bytes) { }

	public Utf8String() { }

	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public Byte[] get_Bytes() { }

	public byte get_Item(int index) { }

	[CompilerGenerated]
	public int get_Length() { }

	private string get_Utf16() { }

	public virtual int GetHashCode() { }

	public static Utf8String op_Addition(Utf8String left, Utf8String right) { }

	public static bool op_Equality(Utf8String left, Utf8String right) { }

	public static Utf8String op_Explicit(Byte[] other) { }

	public static Byte[] op_Explicit(Utf8String other) { }

	public static Utf8String op_Implicit(string other) { }

	public static string op_Implicit(Utf8String other) { }

	public static bool op_Inequality(Utf8String left, Utf8String right) { }

	[CompilerGenerated]
	private void set_Bytes(Byte[] value) { }

	public void set_Item(int index, byte value) { }

	[CompilerGenerated]
	private void set_Length(int value) { }

	private void set_Utf16(string value) { }

	public virtual string ToString() { }

}

