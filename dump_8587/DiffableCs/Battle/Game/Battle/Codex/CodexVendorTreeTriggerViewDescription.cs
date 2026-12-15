namespace Game.Battle.Codex;

public class CodexVendorTreeTriggerViewDescription : ISerializationCallbackReceiver
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CodexDescription> <Codex>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private List<IdentifiedProperty`1<VendorTreeNodeDescription>> <Nodes>k__BackingField; //Field offset: 0x20

	public private IdentifiedProperty<CodexDescription> Codex
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<IdentifiedProperty`1<VendorTreeNodeDescription>> Nodes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CodexVendorTreeTriggerViewDescription() { }

	[CompilerGenerated]
	public IdentifiedProperty<CodexDescription> get_Codex() { }

	[CompilerGenerated]
	public List<IdentifiedProperty`1<VendorTreeNodeDescription>> get_Nodes() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Codex(IdentifiedProperty<CodexDescription> value) { }

	[CompilerGenerated]
	private void set_Nodes(List<IdentifiedProperty`1<VendorTreeNodeDescription>> value) { }

}

