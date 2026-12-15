namespace Game.Battle.VendorTree;

public class VendorTreeTooltipIntentionUpdater : IUpdater
{
	private readonly VendorTreeDialogModel _model; //Field offset: 0x10
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x18
	private VendorTreeNodeDescription _selectionNode; //Field offset: 0x20
	private bool _isSelectionNodeLockedByImprisonmentYears; //Field offset: 0x28
	private readonly Dictionary<VendorTreeNodeDescription, IDisposableContent`1<VendorTreeItemView>> _nodeContents; //Field offset: 0x30

	public VendorTreeTooltipIntentionUpdater(VendorTreeDialogModel model, BattleCharacterModel battleCharacterModel, VendorTreeViewContext viewContext) { }

	public override void Update() { }

}

