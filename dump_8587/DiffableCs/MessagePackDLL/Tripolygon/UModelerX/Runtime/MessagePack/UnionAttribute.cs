namespace Tripolygon.UModelerX.Runtime.MessagePack;

[AttributeUsage(1028, AllowMultiple = True, Inherited = False)]
public class UnionAttribute : Attribute
{
	[CompilerGenerated]
	private int <Key>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Type <SubType>k__BackingField; //Field offset: 0x18

	public private int Key
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Type SubType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public UnionAttribute(int key, Type subType) { }

	[CompilerGenerated]
	public int get_Key() { }

	[CompilerGenerated]
	public Type get_SubType() { }

	[CompilerGenerated]
	private void set_Key(int value) { }

	[CompilerGenerated]
	private void set_SubType(Type value) { }

}

