namespace Game.Battle.HideObject;

public class PlayerHideObjectAnimationUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly LocationDescription _location; //Field offset: 0x18
	private readonly LocationHideObjectDescription _locationHideObjectDescription; //Field offset: 0x20
	private readonly HideObjectView _view; //Field offset: 0x28
	private bool _isHidden; //Field offset: 0x30
	private bool _isInited; //Field offset: 0x31

	public PlayerHideObjectAnimationUpdater(HideObjectView view, LocationHideObjectDescription locationHideObjectDescription, IBattleEntitiesModel battleEntitiesModel, LocationDescription location) { }

	public override void Update() { }

}

