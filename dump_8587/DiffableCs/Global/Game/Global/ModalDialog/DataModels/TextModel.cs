namespace Game.Global.ModalDialog.DataModels;

public class TextModel : IEquatable<TextModel>
{
	[CompilerGenerated]
	private readonly LocalizedString <LocalizedString>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly List<IPlaceholderModel> <Placeholders>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public LocalizedString LocalizedString
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public List<IPlaceholderModel> Placeholders
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TextModel(LocalizedString LocalizedString, List<IPlaceholderModel> Placeholders = null) { }

	[CompilerGenerated]
	protected TextModel(TextModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override TextModel <Clone>$() { }

	public void Apply() { }

	[CompilerGenerated]
	public void Deconstruct(out LocalizedString LocalizedString, out List<IPlaceholderModel>& Placeholders) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(TextModel other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public LocalizedString get_LocalizedString() { }

	[CompilerGenerated]
	public List<IPlaceholderModel> get_Placeholders() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(TextModel left, TextModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(TextModel left, TextModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_LocalizedString(LocalizedString value) { }

	[CompilerGenerated]
	public void set_Placeholders(List<IPlaceholderModel> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

