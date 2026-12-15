namespace Epic.OnlineServices.Sessions;

public struct AttributeData
{
	[CompilerGenerated]
	private Utf8String <Key>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private AttributeDataValue <Value>k__BackingField; //Field offset: 0x8

	public Utf8String Key
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public AttributeDataValue Value
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 37
		[CompilerGenerated]
		 set { } //Length: 44
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Utf8String get_Key() { }

	[CompilerGenerated]
	[IsReadOnly]
	public AttributeDataValue get_Value() { }

	[CompilerGenerated]
	public void set_Key(Utf8String value) { }

	[CompilerGenerated]
	public void set_Value(AttributeDataValue value) { }

}

