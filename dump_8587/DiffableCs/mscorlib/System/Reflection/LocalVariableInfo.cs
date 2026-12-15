namespace System.Reflection;

[ComVisible(True)]
public class LocalVariableInfo
{
	internal Type type; //Field offset: 0x10
	internal bool is_pinned; //Field offset: 0x18
	internal ushort position; //Field offset: 0x1A

	public override int LocalIndex
	{
		 get { } //Length: 5
	}

	public override Type LocalType
	{
		 get { } //Length: 5
	}

	protected LocalVariableInfo() { }

	public override int get_LocalIndex() { }

	public override Type get_LocalType() { }

	public virtual string ToString() { }

}

