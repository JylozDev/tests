namespace Game.Battle.UiUpdater;

public class DeathScreenReviveInputUpdater : IUpdater
{
	private readonly DeathScreenView _view; //Field offset: 0x10
	private readonly NetworkStatusModel _networkStatusModel; //Field offset: 0x18
	private readonly GlobalModel _globalModel; //Field offset: 0x20
	private readonly DeathScreenModel _model; //Field offset: 0x28
	private bool _isReviving; //Field offset: 0x30

	public DeathScreenReviveInputUpdater(DeathScreenView view, NetworkStatusModel networkStatusModel, BattleModel battleModel, GlobalModel globalModel) { }

	private void InvokeAutoRevive() { }

	private void InvokeClickAction(ReviveButtonModel model) { }

	public override void Update() { }

}

