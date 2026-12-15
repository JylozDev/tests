namespace Game.Battle.VendorTree;

public class VendorTreeItemViewUpdater : IUpdater
{
	private readonly VendorTreeDialogModel _model; //Field offset: 0x10
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x18
	private readonly RegionUserSettlementModel _settlementModel; //Field offset: 0x20
	private readonly UnlockedVendorTreeNodesModel _unlockedVendorTreeNodes; //Field offset: 0x28
	private readonly BattleCharacterModel _battleCharacterModel; //Field offset: 0x30
	private readonly VendorTreeNodeDescription _nodeDescription; //Field offset: 0x38
	private readonly VendorTreeNodeParams _nodeParams; //Field offset: 0x40
	private readonly VendorTreeItemView _view; //Field offset: 0x48
	private Nullable<Boolean> _isSelected; //Field offset: 0x50
	private Nullable<Boolean> _isNew; //Field offset: 0x52

	public VendorTreeItemViewUpdater(VendorTreeDialogModel model, PlayerPrefsModel playerPrefsModel, BattleCharacterModel battleCharacterModel, RegionUserSettlementModel settlementModel, VendorTreeNodeDescription nodeDescription, VendorTreeItemView view, GlobalScreenContent globalScreenContent) { }

	private UnlockState GetState() { }

	public override void Update() { }

	private void UpdateNew(bool isSelected) { }

}

