namespace Game.Battle.Ui.HUD;

public class BattleDirtyCashUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly DirtyCashModel _dirtyCashModel; //Field offset: 0x18
	private readonly MoneyView _view; //Field offset: 0x20
	private readonly ScreenOpenChecker _screensToShowChecker; //Field offset: 0x28

	public BattleDirtyCashUpdater(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, DirtyCashModel dirtyCashModel, MoneyView view) { }

	private bool NeedShow() { }

	private void Refresh() { }

	public override void Update() { }

}

