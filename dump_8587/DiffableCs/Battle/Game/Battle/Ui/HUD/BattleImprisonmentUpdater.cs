namespace Game.Battle.Ui.HUD;

public class BattleImprisonmentUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly TermImprisonmentView _view; //Field offset: 0x18
	private readonly ScreenOpenChecker _screensToShowChecker; //Field offset: 0x20

	public BattleImprisonmentUpdater(GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, TermImprisonmentView view) { }

	private bool NeedShow() { }

	public override void Update() { }

}

