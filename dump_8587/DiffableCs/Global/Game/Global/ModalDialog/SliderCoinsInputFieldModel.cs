namespace Game.Global.ModalDialog;

[Nullable(0)]
[NullableContext(1)]
public class SliderCoinsInputFieldModel : SliderInputFieldModel, IEquatable<SliderCoinsInputFieldModel>
{

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[NullableContext(0)]
	public SliderCoinsInputFieldModel(LocalizedString Text, int MinValue, int MaxValue, int CurrentValue, int MaxCurrentValue, int Multiply, bool ThousandsSeparator = false) { }

	[CompilerGenerated]
	protected SliderCoinsInputFieldModel(SliderCoinsInputFieldModel original) { }

	[CompilerGenerated]
	public virtual ModalComponentModel <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(0)]
	public void Deconstruct(out LocalizedString Text, out int MinValue, out int MaxValue, out int CurrentValue, out int MaxCurrentValue, out int Multiply, out bool ThousandsSeparator) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(SliderInputFieldModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(SliderCoinsInputFieldModel other) { }

	[CompilerGenerated]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(SliderCoinsInputFieldModel left, SliderCoinsInputFieldModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(SliderCoinsInputFieldModel left, SliderCoinsInputFieldModel right) { }

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

