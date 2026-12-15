namespace Game.Global.ModalDialog;

public class InputValidationModel : IEquatable<InputValidationModel>
{
	[CompilerGenerated]
	private static readonly InputValidationModel <Empty>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <CharactersLimit>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly TextValidator <Validator>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly NotificationValidationModel <Advice>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly NotificationValidationModel <Final>k__BackingField; //Field offset: 0x28

	public NotificationValidationModel Advice
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int CharactersLimit
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public static InputValidationModel Empty
	{
		[CompilerGenerated]
		 get { } //Length: 78
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public NotificationValidationModel Final
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public TextValidator Validator
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	private static InputValidationModel() { }

	[CompilerGenerated]
	protected InputValidationModel(InputValidationModel original) { }

	public InputValidationModel() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override InputValidationModel <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(InputValidationModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	public NotificationValidationModel get_Advice() { }

	[CompilerGenerated]
	public int get_CharactersLimit() { }

	[CompilerGenerated]
	public static InputValidationModel get_Empty() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public NotificationValidationModel get_Final() { }

	[CompilerGenerated]
	public TextValidator get_Validator() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(InputValidationModel left, InputValidationModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(InputValidationModel left, InputValidationModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Advice(NotificationValidationModel value) { }

	[CompilerGenerated]
	public void set_CharactersLimit(int value) { }

	[CompilerGenerated]
	public void set_Final(NotificationValidationModel value) { }

	[CompilerGenerated]
	public void set_Validator(TextValidator value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

