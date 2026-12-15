namespace Game.Global.Codex.Updaters;

public class EnqueueCodexHintsByTriggersUpdater : IUpdater
{
	private readonly ClientCodexModel _model; //Field offset: 0x10
	private readonly ChangedSlotsInventoryModel _changedSlotsModel; //Field offset: 0x18
	private readonly CodexTriggersViewDescriptions _viewDescriptions; //Field offset: 0x20
	private readonly CharacterCargoModel _cargoModel; //Field offset: 0x28
	private readonly UnlockedVendorTreeNodesModel _unlockedNodes; //Field offset: 0x30
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Node", "Codex"})]
	private readonly List<ValueTuple`2<VendorTreeNodeDescription, CodexDescription>> _pendingVendorTreeTriggers; //Field offset: 0x38
	private CargoDescription _wasCargo; //Field offset: 0x40

	public EnqueueCodexHintsByTriggersUpdater(ClientCodexModel model, ChangedSlotsInventoryModel changedSlotsModel, CodexTriggersViewDescriptions viewDescriptions, CharacterCargoModel cargoModel, UnlockedVendorTreeNodesModel unlockedNodes) { }

	public override void Update() { }

}

