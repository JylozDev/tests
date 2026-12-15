namespace Game.Global.ModalDialog.DataModels.PlaceholderModels;

public class StringPlaceholderModel : IPlaceholderModel, IEquatable<StringPlaceholderModel>
{
	[CompilerGenerated]
	private readonly string <Key>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Value>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public string Key
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public StringPlaceholderModel(string Key, string Value) { }

	[CompilerGenerated]
	protected StringPlaceholderModel(StringPlaceholderModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override StringPlaceholderModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string Key, out string Value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(StringPlaceholderModel other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public string get_Key() { }

	[CompilerGenerated]
	public string get_Value() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(StringPlaceholderModel left, StringPlaceholderModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(StringPlaceholderModel left, StringPlaceholderModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Key(string value) { }

	[CompilerGenerated]
	public void set_Value(string value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

