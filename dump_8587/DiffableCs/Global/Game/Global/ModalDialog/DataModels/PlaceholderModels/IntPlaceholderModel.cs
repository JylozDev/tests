namespace Game.Global.ModalDialog.DataModels.PlaceholderModels;

public class IntPlaceholderModel : IPlaceholderModel, IEquatable<IntPlaceholderModel>
{
	[CompilerGenerated]
	private readonly string <Key>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <Value>k__BackingField; //Field offset: 0x18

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

	public int Value
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IntPlaceholderModel(string Key, int Value) { }

	[CompilerGenerated]
	protected IntPlaceholderModel(IntPlaceholderModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override IntPlaceholderModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string Key, out int Value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(IntPlaceholderModel other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public string get_Key() { }

	[CompilerGenerated]
	public int get_Value() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(IntPlaceholderModel left, IntPlaceholderModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(IntPlaceholderModel left, IntPlaceholderModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Key(string value) { }

	[CompilerGenerated]
	public void set_Value(int value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

