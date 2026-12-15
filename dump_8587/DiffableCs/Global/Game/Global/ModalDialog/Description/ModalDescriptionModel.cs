namespace Game.Global.ModalDialog.Description;

public class ModalDescriptionModel : ModalComponentModel, IEquatable<ModalDescriptionModel>
{
	[CompilerGenerated]
	private readonly IText <Text>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ModalAlignment <ModalAlignment>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public ModalAlignment ModalAlignment
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IText Text
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ModalDescriptionModel(IText Text, ModalAlignment ModalAlignment) { }

	[CompilerGenerated]
	protected ModalDescriptionModel(ModalDescriptionModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ModalComponentModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out IText Text, out ModalAlignment ModalAlignment) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ModalComponentModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ModalDescriptionModel other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public ModalAlignment get_ModalAlignment() { }

	[CompilerGenerated]
	public IText get_Text() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ModalDescriptionModel left, ModalDescriptionModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ModalDescriptionModel left, ModalDescriptionModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_ModalAlignment(ModalAlignment value) { }

	[CompilerGenerated]
	public void set_Text(IText value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

