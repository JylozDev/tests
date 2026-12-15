namespace Game.Global.ModalDialog;

public class MinMaxSliderModel : SliderModel, IEquatable<MinMaxSliderModel>
{
	[CompilerGenerated]
	private readonly IText <MinLabel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IText <MaxLabel>k__BackingField; //Field offset: 0x30

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public IText MaxLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IText MinLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public MinMaxSliderModel(IText MinLabel, IText MaxLabel, int MinValue, int MaxValue, int CurrentValue, int Multiply) { }

	[CompilerGenerated]
	protected MinMaxSliderModel(MinMaxSliderModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ModalComponentModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out IText MinLabel, out IText MaxLabel, out int MinValue, out int MaxValue, out int CurrentValue, out int Multiply) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(SliderModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(MinMaxSliderModel other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public IText get_MaxLabel() { }

	[CompilerGenerated]
	public IText get_MinLabel() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(MinMaxSliderModel left, MinMaxSliderModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(MinMaxSliderModel left, MinMaxSliderModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_MaxLabel(IText value) { }

	[CompilerGenerated]
	public void set_MinLabel(IText value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

