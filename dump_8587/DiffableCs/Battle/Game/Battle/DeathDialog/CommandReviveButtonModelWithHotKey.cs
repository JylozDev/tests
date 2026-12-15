namespace Game.Battle.DeathDialog;

public class CommandReviveButtonModelWithHotKey : ReviveButtonModel, IEquatable<CommandReviveButtonModelWithHotKey>
{
	[CompilerGenerated]
	private readonly ReviveCommand <Command>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly InputAction <HotKey>k__BackingField; //Field offset: 0x28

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

	public InputAction HotKey
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CommandReviveButtonModelWithHotKey(ReviveCommand Command, InputAction HotKey, LocalizedString Title, bool WithCooldown) { }

	[CompilerGenerated]
	protected CommandReviveButtonModelWithHotKey(CommandReviveButtonModelWithHotKey original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ReviveButtonModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out ReviveCommand Command, out InputAction HotKey, out LocalizedString Title, out bool WithCooldown) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ReviveButtonModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(CommandReviveButtonModelWithHotKey other) { }

	[CompilerGenerated]
	public ReviveCommand get_Command() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public InputAction get_HotKey() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(CommandReviveButtonModelWithHotKey left, CommandReviveButtonModelWithHotKey right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(CommandReviveButtonModelWithHotKey left, CommandReviveButtonModelWithHotKey right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Command(ReviveCommand value) { }

	[CompilerGenerated]
	public void set_HotKey(InputAction value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

