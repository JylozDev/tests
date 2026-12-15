namespace Tripolygon.UModelerX.Runtime.MessagePack;

[AttributeUsage(1436, AllowMultiple = False, Inherited = True)]
public class MessagePackFormatterAttribute : Attribute
{
	[CompilerGenerated]
	private Type <FormatterType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Object[] <Arguments>k__BackingField; //Field offset: 0x18

	public private Object[] Arguments
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Type FormatterType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MessagePackFormatterAttribute(Type formatterType) { }

	public MessagePackFormatterAttribute(Type formatterType, Object[] arguments) { }

	[CompilerGenerated]
	public Object[] get_Arguments() { }

	[CompilerGenerated]
	public Type get_FormatterType() { }

	[CompilerGenerated]
	private void set_Arguments(Object[] value) { }

	[CompilerGenerated]
	private void set_FormatterType(Type value) { }

}

