namespace Game.Battle.VendorTree;

public class VendorTreeIsUnlockAvailableModelUpdater : IUpdater
{
	private readonly VendorTreeDialogModel _dialogModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly PlayerEntityModel _player; //Field offset: 0x20
	private readonly BattleModeDescription _battleMode; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30

	public VendorTreeIsUnlockAvailableModelUpdater(BattleModel battleModel, BattleModeDescription battleMode) { }

	public override void Update() { }

}

