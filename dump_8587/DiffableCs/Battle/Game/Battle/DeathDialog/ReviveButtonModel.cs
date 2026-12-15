namespace Game.Battle.DeathDialog;

public class ReviveButtonModel : IEquatable<ReviveButtonModel>
{
	[CompilerGenerated]
	private readonly LocalizedString <Title>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <WithCooldown>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsHidden>k__BackingField; //Field offset: 0x19

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public bool IsHidden
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public LocalizedString Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool WithCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ReviveButtonModel(LocalizedString Title, bool WithCooldown) { }

	[CompilerGenerated]
	protected ReviveButtonModel(ReviveButtonModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override ReviveButtonModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out LocalizedString Title, out bool WithCooldown) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ReviveButtonModel other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public bool get_IsHidden() { }

	[CompilerGenerated]
	public LocalizedString get_Title() { }

	[CompilerGenerated]
	public bool get_WithCooldown() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ReviveButtonModel left, ReviveButtonModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ReviveButtonModel left, ReviveButtonModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_IsHidden(bool value) { }

	[CompilerGenerated]
	public void set_Title(LocalizedString value) { }

	[CompilerGenerated]
	public void set_WithCooldown(bool value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

