namespace Game.Battle.UiUpdater;

public class SurrenderOrderButtonViewUpdater : IUpdater
{
	private readonly SurrenderOrderView _uiView; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20

	public SurrenderOrderButtonViewUpdater(SurrenderOrderView uiView, IBattleEntitiesModel battleEntitiesModel, INow now) { }

	public override void Update() { }

}

