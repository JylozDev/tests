namespace Game.Battle.SideMenu;

public class BattleSuicideTimerModelUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly SettingsDialogModel _model; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20

	public BattleSuicideTimerModelUpdater(IBattleEntitiesModel battleEntitiesModel, SettingsDialogModel model, INow now) { }

	public override void Update() { }

}

