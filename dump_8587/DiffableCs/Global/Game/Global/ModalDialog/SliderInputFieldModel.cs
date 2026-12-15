namespace Game.Global.ModalDialog;

public class SliderInputFieldModel : SliderModel, IEquatable<SliderInputFieldModel>
{
	[CompilerGenerated]
	private readonly LocalizedString <Text>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <ThousandsSeparator>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private bool <InputFieldChanged>k__BackingField; //Field offset: 0x31
	[CompilerGenerated]
	private bool <IsFocused>k__BackingField; //Field offset: 0x32

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public bool InputFieldChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsFocused
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public LocalizedString Text
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool ThousandsSeparator
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public SliderInputFieldModel(LocalizedString Text, int MinValue, int MaxValue, int CurrentValue, int MaxCurrentValue, int Multiply, bool ThousandsSeparator = false) { }

	[CompilerGenerated]
	protected SliderInputFieldModel(SliderInputFieldModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ModalComponentModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out LocalizedString Text, out int MinValue, out int MaxValue, out int CurrentValue, out int MaxCurrentValue, out int Multiply, out bool ThousandsSeparator) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(SliderInputFieldModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(SliderModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public bool get_InputFieldChanged() { }

	[CompilerGenerated]
	public bool get_IsFocused() { }

	[CompilerGenerated]
	public LocalizedString get_Text() { }

	[CompilerGenerated]
	public bool get_ThousandsSeparator() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(SliderInputFieldModel left, SliderInputFieldModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(SliderInputFieldModel left, SliderInputFieldModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_InputFieldChanged(bool value) { }

	[CompilerGenerated]
	public void set_IsFocused(bool value) { }

	[CompilerGenerated]
	public void set_Text(LocalizedString value) { }

	[CompilerGenerated]
	public void set_ThousandsSeparator(bool value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

