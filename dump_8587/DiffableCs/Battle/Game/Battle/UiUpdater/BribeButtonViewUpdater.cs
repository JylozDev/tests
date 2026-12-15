namespace Game.Battle.UiUpdater;

public class BribeButtonViewUpdater : IUpdater
{
	private readonly ForceLeavePanelView _uiView; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18

	public BribeButtonViewUpdater(ForceLeavePanelView uiView, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

