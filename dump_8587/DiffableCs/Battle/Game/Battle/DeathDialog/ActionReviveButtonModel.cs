namespace Game.Battle.DeathDialog;

public class ActionReviveButtonModel : ReviveButtonModel, IEquatable<ActionReviveButtonModel>
{
	[CompilerGenerated]
	private readonly Action <Action>k__BackingField; //Field offset: 0x20

	public Action Action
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

	public ActionReviveButtonModel(Action Action, LocalizedString Title, bool WithCooldown) { }

	[CompilerGenerated]
	protected ActionReviveButtonModel(ActionReviveButtonModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ReviveButtonModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out Action Action, out LocalizedString Title, out bool WithCooldown) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ReviveButtonModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ActionReviveButtonModel other) { }

	[CompilerGenerated]
	public Action get_Action() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ActionReviveButtonModel left, ActionReviveButtonModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ActionReviveButtonModel left, ActionReviveButtonModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Action(Action value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

