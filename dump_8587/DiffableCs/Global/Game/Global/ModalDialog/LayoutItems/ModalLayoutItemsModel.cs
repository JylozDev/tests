namespace Game.Global.ModalDialog.LayoutItems;

public class ModalLayoutItemsModel : ModalComponentModel, IEquatable<ModalLayoutItemsModel>
{
	[CompilerGenerated]
	private readonly IReadOnlyList<ModalLayoutItemModel> <Items>k__BackingField; //Field offset: 0x10

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public IReadOnlyList<ModalLayoutItemModel> Items
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ModalLayoutItemsModel(IReadOnlyList<ModalLayoutItemModel> Items) { }

	[CompilerGenerated]
	protected ModalLayoutItemsModel(ModalLayoutItemsModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ModalComponentModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyList<ModalLayoutItemModel>& Items) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ModalComponentModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ModalLayoutItemsModel other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public IReadOnlyList<ModalLayoutItemModel> get_Items() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ModalLayoutItemsModel left, ModalLayoutItemsModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ModalLayoutItemsModel left, ModalLayoutItemsModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Items(IReadOnlyList<ModalLayoutItemModel> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

