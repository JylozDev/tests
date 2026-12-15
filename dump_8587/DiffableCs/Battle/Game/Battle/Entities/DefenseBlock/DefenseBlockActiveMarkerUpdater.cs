namespace Game.Battle.Entities.DefenseBlock;

public class DefenseBlockActiveMarkerUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly Markers3DModel _markers3DModel; //Field offset: 0x18
	private readonly DefenseBlockPublicModel _defenseBlock; //Field offset: 0x20
	private readonly Vector3 _position; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x38
	private Marker3DModel _repairMarker; //Field offset: 0x40
	private bool _isActive; //Field offset: 0x48

	public DefenseBlockActiveMarkerUpdater(BattleModel battleModel, DefenseBlockPublicModel defenseBlock, Vector3 position, IRegisterDisposable disposable) { }

	private void CreateMarker() { }

	private void RemoveMarker() { }

	public override void Update() { }

}

