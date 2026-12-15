namespace Game.Battle.Map;

public class PlayerAnimationMarkerUpdater : IUpdater
{
	private readonly MapSizeModel _mapSizeModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly MapDialogView _view; //Field offset: 0x20

	public PlayerAnimationMarkerUpdater(MapDialogView view, MapSizeModel mapSizeModel, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

