namespace Game.Global.ModalDialog;

[Nullable(0)]
[NullableContext(1)]
public class SliderModel : ModalComponentModel, IEquatable<SliderModel>
{
	[CompilerGenerated]
	private readonly int <Multiply>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <MinValue>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private int <MaxValue>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private int <CurrentValue>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private int <MaxCurrentValue>k__BackingField; //Field offset: 0x20

	public int CurrentValue
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public int MaxCurrentValue
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int MaxValue
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int MinValue
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Multiply
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public SliderModel(int MinValue, int MaxValue, int CurrentValue, int MaxCurrentValue, int Multiply) { }

	[CompilerGenerated]
	protected SliderModel(SliderModel original) { }

	[CompilerGenerated]
	public virtual ModalComponentModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out int MinValue, out int MaxValue, out int CurrentValue, out int MaxCurrentValue, out int Multiply) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(SliderModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ModalComponentModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public int get_CurrentValue() { }

	[CompilerGenerated]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public int get_MaxCurrentValue() { }

	[CompilerGenerated]
	public int get_MaxValue() { }

	[CompilerGenerated]
	public int get_MinValue() { }

	[CompilerGenerated]
	public int get_Multiply() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(SliderModel left, SliderModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(SliderModel left, SliderModel right) { }

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_CurrentValue(int value) { }

	[CompilerGenerated]
	public void set_MaxCurrentValue(int value) { }

	[CompilerGenerated]
	public void set_MaxValue(int value) { }

	[CompilerGenerated]
	public void set_MinValue(int value) { }

	[CompilerGenerated]
	public void set_Multiply(int value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

