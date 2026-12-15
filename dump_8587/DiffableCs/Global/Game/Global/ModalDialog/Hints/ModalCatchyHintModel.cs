namespace Game.Global.ModalDialog.Hints;

[Nullable(0)]
[NullableContext(1)]
public class ModalCatchyHintModel : ModalComponentModel, IEquatable<ModalCatchyHintModel>
{
	[Nullable(0)]
	public IText Hint; //Field offset: 0x10

	[CompilerGenerated]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	[CompilerGenerated]
	protected ModalCatchyHintModel(ModalCatchyHintModel original) { }

	public ModalCatchyHintModel() { }

	[CompilerGenerated]
	public virtual ModalComponentModel <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ModalComponentModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ModalCatchyHintModel other) { }

	[CompilerGenerated]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ModalCatchyHintModel left, ModalCatchyHintModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ModalCatchyHintModel left, ModalCatchyHintModel right) { }

	[CompilerGenerated]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

