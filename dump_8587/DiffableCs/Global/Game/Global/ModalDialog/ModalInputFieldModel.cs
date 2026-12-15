namespace Game.Global.ModalDialog;

public class ModalInputFieldModel : ModalComponentModel, IEquatable<ModalInputFieldModel>
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public ModalInputFieldModel <>4__this; //Field offset: 0x10
		public Action submitInput; //Field offset: 0x18

		public <>c__DisplayClass15_0() { }

		internal void <WrapSubmitWithFinalValidation>b__0() { }

	}

	[CompilerGenerated]
	private readonly InputValidationModel <Validation>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ValueModel <Value>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IText <Placeholder>k__BackingField; //Field offset: 0x20

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public IText Placeholder
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public InputValidationModel Validation
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ValueModel Value
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ModalInputFieldModel(InputValidationModel Validation, ValueModel Value, IText Placeholder) { }

	[CompilerGenerated]
	protected ModalInputFieldModel(ModalInputFieldModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ModalComponentModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out InputValidationModel Validation, out ValueModel Value, out IText Placeholder) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ModalComponentModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ModalInputFieldModel other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public IText get_Placeholder() { }

	[CompilerGenerated]
	public InputValidationModel get_Validation() { }

	[CompilerGenerated]
	public ValueModel get_Value() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ModalInputFieldModel left, ModalInputFieldModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ModalInputFieldModel left, ModalInputFieldModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Placeholder(IText value) { }

	[CompilerGenerated]
	public void set_Validation(InputValidationModel value) { }

	[CompilerGenerated]
	public void set_Value(ValueModel value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

	public Action WrapSubmitWithFinalValidation(Action submitInput) { }

}

