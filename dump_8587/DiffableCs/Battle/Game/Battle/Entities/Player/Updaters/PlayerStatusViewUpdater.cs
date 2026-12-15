namespace Game.Battle.Entities.Player.Updaters;

public class PlayerStatusViewUpdater : IUpdater
{
	private readonly KeyboardMemberPanelView _uiView; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18

	public PlayerStatusViewUpdater(KeyboardMemberPanelView uiView, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

