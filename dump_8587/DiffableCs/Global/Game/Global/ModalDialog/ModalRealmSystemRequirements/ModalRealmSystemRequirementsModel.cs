namespace Game.Global.ModalDialog.ModalRealmSystemRequirements;

public class ModalRealmSystemRequirementsModel : ModalComponentModel, IEquatable<ModalRealmSystemRequirementsModel>
{
	[CompilerGenerated]
	private readonly List<RealmSystemRequirement> <Requirements>k__BackingField; //Field offset: 0x10

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public List<RealmSystemRequirement> Requirements
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ModalRealmSystemRequirementsModel(List<RealmSystemRequirement> Requirements) { }

	[CompilerGenerated]
	protected ModalRealmSystemRequirementsModel(ModalRealmSystemRequirementsModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ModalComponentModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out List<RealmSystemRequirement>& Requirements) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ModalComponentModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ModalRealmSystemRequirementsModel other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public List<RealmSystemRequirement> get_Requirements() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ModalRealmSystemRequirementsModel left, ModalRealmSystemRequirementsModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ModalRealmSystemRequirementsModel left, ModalRealmSystemRequirementsModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Requirements(List<RealmSystemRequirement> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

