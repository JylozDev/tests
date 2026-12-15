namespace Game.Global.ModalDialog.TransferCoin;

public class ModalTransferCoinModel : ModalComponentModel, IEquatable<ModalTransferCoinModel>
{
	[CompilerGenerated]
	private bool <IsFocused>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <Value>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private IText <Error>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public IText Error
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IsFocused
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int Value
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ModalTransferCoinModel() { }

	[CompilerGenerated]
	protected ModalTransferCoinModel(ModalTransferCoinModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ModalComponentModel <Clone>$() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ModalTransferCoinModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ModalComponentModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public IText get_Error() { }

	[CompilerGenerated]
	public bool get_IsFocused() { }

	[CompilerGenerated]
	public int get_Value() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ModalTransferCoinModel left, ModalTransferCoinModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ModalTransferCoinModel left, ModalTransferCoinModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Error(IText value) { }

	[CompilerGenerated]
	public void set_IsFocused(bool value) { }

	[CompilerGenerated]
	public void set_Value(int value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

