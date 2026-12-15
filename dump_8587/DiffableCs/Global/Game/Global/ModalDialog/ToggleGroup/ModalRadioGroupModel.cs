namespace Game.Global.ModalDialog.ToggleGroup;

public class ModalRadioGroupModel : ModalComponentModel, IEquatable<ModalRadioGroupModel>
{
	[CompilerGenerated]
	private readonly LocalizedString[] <Labels>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ModalRadioGroupSelectionModel <Model>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public LocalizedString[] Labels
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ModalRadioGroupSelectionModel Model
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ModalRadioGroupModel(LocalizedString[] Labels, ModalRadioGroupSelectionModel Model) { }

	[CompilerGenerated]
	protected ModalRadioGroupModel(ModalRadioGroupModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ModalComponentModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out LocalizedString[] Labels, out ModalRadioGroupSelectionModel Model) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ModalComponentModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ModalRadioGroupModel other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public LocalizedString[] get_Labels() { }

	[CompilerGenerated]
	public ModalRadioGroupSelectionModel get_Model() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ModalRadioGroupModel left, ModalRadioGroupModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ModalRadioGroupModel left, ModalRadioGroupModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Labels(LocalizedString[] value) { }

	[CompilerGenerated]
	public void set_Model(ModalRadioGroupSelectionModel value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

