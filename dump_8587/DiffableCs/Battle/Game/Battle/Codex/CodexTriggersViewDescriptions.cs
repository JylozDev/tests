namespace Game.Battle.Codex;

[HelpURL("https://confluence.i.kefir.games/pages/viewpage.action?pageId=189767597")]
public class CodexTriggersViewDescriptions : ScriptableObject
{
	[SerializeField]
	private List<CodexInventoryTriggerViewDescription> _newItemsTriggers; //Field offset: 0x18
	[SerializeField]
	private List<CodexCargoTriggerViewDescription> _cargosInHandsTriggers; //Field offset: 0x20
	[SerializeField]
	private List<CodexVendorTreeTriggerViewDescription> _vendorTreeNodesTriggers; //Field offset: 0x28
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Node", "Codex"})]
	private List<ValueTuple`2<VendorTreeNodeDescription, CodexDescription>> <VendorTreeNodeTriggers>k__BackingField; //Field offset: 0x30
	private readonly Dictionary<String, CodexDescription> _codexByNewItems; //Field offset: 0x38
	private readonly Dictionary<String, CodexDescription> _codexByCargosInHands; //Field offset: 0x40
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Node", "Codex"})]
	private readonly List<ValueTuple`2<VendorTreeNodeDescription, CodexDescription>> _vendorTreeNodeTriggersList; //Field offset: 0x48

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Node", "Codex"})]
	public private List<ValueTuple`2<VendorTreeNodeDescription, CodexDescription>> VendorTreeNodeTriggers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CodexTriggersViewDescriptions() { }

	[CompilerGenerated]
	public List<ValueTuple`2<VendorTreeNodeDescription, CodexDescription>> get_VendorTreeNodeTriggers() { }

	public void OnEnable() { }

	[CompilerGenerated]
	private void set_VendorTreeNodeTriggers(List<ValueTuple`2<VendorTreeNodeDescription, CodexDescription>> value) { }

	public bool TryGetValue(InventoryItemDescription item, out CodexDescription codexDescription) { }

	public bool TryGetValue(CargoDescription cargo, out CodexDescription codexDescription) { }

}

