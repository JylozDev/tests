namespace Game.Battle.DeathDialog;

public class CommandReviveButtonModel : ReviveButtonModel, IEquatable<CommandReviveButtonModel>
{
	[CompilerGenerated]
	private readonly ReviveCommand <Command>k__BackingField; //Field offset: 0x20

	public ReviveCommand Command
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public CommandReviveButtonModel(ReviveCommand Command, LocalizedString Title, bool WithCooldown) { }

	[CompilerGenerated]
	protected CommandReviveButtonModel(CommandReviveButtonModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ReviveButtonModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out ReviveCommand Command, out LocalizedString Title, out bool WithCooldown) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ReviveButtonModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(CommandReviveButtonModel other) { }

	[CompilerGenerated]
	public ReviveCommand get_Command() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(CommandReviveButtonModel left, CommandReviveButtonModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(CommandReviveButtonModel left, CommandReviveButtonModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Command(ReviveCommand value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

