namespace Game.Battle.Codex;

public class CodexInventoryTriggerViewDescription : ISerializationCallbackReceiver
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CodexDescription> <Codex>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private List<IdentifiedProperty`1<InventoryItemDescription>> <Items>k__BackingField; //Field offset: 0x20

	public private IdentifiedProperty<CodexDescription> Codex
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<IdentifiedProperty`1<InventoryItemDescription>> Items
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CodexInventoryTriggerViewDescription() { }

	[CompilerGenerated]
	public IdentifiedProperty<CodexDescription> get_Codex() { }

	[CompilerGenerated]
	public List<IdentifiedProperty`1<InventoryItemDescription>> get_Items() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Codex(IdentifiedProperty<CodexDescription> value) { }

	[CompilerGenerated]
	private void set_Items(List<IdentifiedProperty`1<InventoryItemDescription>> value) { }

}

