namespace TalkSystem.TalkSystem.Nodes.Primitives;

public class ValueData
{
	[SerializeField]
	private string _value; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private ValueType <Type>k__BackingField; //Field offset: 0x18

	public private ValueType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public ValueData() { }

	public ValueData(ValueType type, string value) { }

	[CompilerGenerated]
	public ValueType get_Type() { }

	public TEnum GetEnum() { }

	public int GetInt() { }

	public string GetString() { }

	[CompilerGenerated]
	private void set_Type(ValueType value) { }

}

