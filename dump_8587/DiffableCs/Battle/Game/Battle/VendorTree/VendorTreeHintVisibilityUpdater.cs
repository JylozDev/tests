namespace Game.Battle.VendorTree;

public class VendorTreeHintVisibilityUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly BattleModeDescription _battleMode; //Field offset: 0x18
	private readonly GameObject _hintContainer; //Field offset: 0x20
	private Nullable<Boolean> _wasVisible; //Field offset: 0x28

	public VendorTreeHintVisibilityUpdater(IBattleEntitiesModel battleEntitiesModel, BattleModeDescription battleMode, GameObject hintContainer) { }

	private bool IsHintAvailable() { }

	public override void Update() { }

}

