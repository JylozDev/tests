namespace Game.Global.ModalDialog;

public class ModalViewDescriptionModel : ModalComponentModel, IEquatable<ModalViewDescriptionModel`1<T>>
{
	[CompilerGenerated]
	private readonly T <Description>k__BackingField; //Field offset: 0x0

	public T Description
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
		 get { } //Length: 57
	}

	public ModalViewDescriptionModel`1(T Description) { }

	[CompilerGenerated]
	protected ModalViewDescriptionModel`1(ModalViewDescriptionModel<T> original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ModalComponentModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out T Description) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ModalComponentModel other) { }

	[CompilerGenerated]
	public override bool Equals(ModalViewDescriptionModel<T> other) { }

	[CompilerGenerated]
	public T get_Description() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	public static bool op_Equality(ModalViewDescriptionModel<T> left, ModalViewDescriptionModel<T> right) { }

	[CompilerGenerated]
	public static bool op_Inequality(ModalViewDescriptionModel<T> left, ModalViewDescriptionModel<T> right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Description(T value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

