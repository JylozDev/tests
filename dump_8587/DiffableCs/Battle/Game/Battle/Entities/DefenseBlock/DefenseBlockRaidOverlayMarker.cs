namespace Game.Battle.Entities.DefenseBlock;

public class DefenseBlockRaidOverlayMarker : IUpdater
{
	private enum OverlayRaidState : int
	{
		None = 0,
		PartiallyRaided = 1,
		Raided = 2,
	}

	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly MarkersModel _markersModel; //Field offset: 0x18
	private readonly DefenseBlockPublicModel _defenseBlock; //Field offset: 0x20
	private readonly DefenseBlockModel _defenseBlockModel; //Field offset: 0x28
	private readonly Vector3 _position; //Field offset: 0x30
	private readonly INow _now; //Field offset: 0x40
	private IMarkerModel _currentMarker; //Field offset: 0x48
	private OverlayRaidState _state; //Field offset: 0x50

	public DefenseBlockRaidOverlayMarker(BattleModel battleModel, DefenseBlockPublicModel defenseBlock, DefenseBlockModel defenseBlockModel, Vector3 position, IRegisterDisposable disposable) { }

	private void CreateMarker(Marker marker) { }

	private OverlayRaidState GetState() { }

	private void TryRemoveMarker() { }

	public override void Update() { }

}

