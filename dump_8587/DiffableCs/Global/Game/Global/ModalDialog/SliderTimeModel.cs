namespace Game.Global.ModalDialog;

public class SliderTimeModel : MinMaxSliderModel, IEquatable<SliderTimeModel>
{
	[CompilerGenerated]
	private readonly IText <ValueLabel>k__BackingField; //Field offset: 0x38

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public IText ValueLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SliderTimeModel(IText ValueLabel, IText MinLabel, IText MaxLabel, int MinValue, int MaxValue, int CurrentValue) { }

	[CompilerGenerated]
	protected SliderTimeModel(SliderTimeModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ModalComponentModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out IText ValueLabel, out IText MinLabel, out IText MaxLabel, out int MinValue, out int MaxValue, out int CurrentValue) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(MinMaxSliderModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(SliderTimeModel other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public IText get_ValueLabel() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(SliderTimeModel left, SliderTimeModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(SliderTimeModel left, SliderTimeModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_ValueLabel(IText value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

