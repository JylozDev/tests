namespace Game.Battle.Entities.DefenseBlock;

public class DefenseBlockRaid3DMarkerUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly Markers3DModel _markers3DModel; //Field offset: 0x18
	private readonly DefenseBlockPublicModel _defenseBlock; //Field offset: 0x20
	private readonly Vector3 _position; //Field offset: 0x28
	private readonly BattleScreenContent _battleScreenContent; //Field offset: 0x38
	private readonly DefenseBlockModel _defenseBlockModel; //Field offset: 0x40
	private readonly HashSet<Collider> _viewColliders; //Field offset: 0x48
	private readonly INow _now; //Field offset: 0x50
	private Marker3DBlockRaidModel _raidMarker; //Field offset: 0x58
	private bool _canBeRepaired; //Field offset: 0x60

	public DefenseBlockRaid3DMarkerUpdater(BattleModel battleModel, DefenseBlockPublicModel defenseBlock, HashSet<Collider> viewColliders, Vector3 position, BattleScreenContent battleScreenContent, DefenseBlockModel defenseBlockModel, IRegisterDisposable disposable) { }

	private void CreateOrUpdateMarker(RaidMarkerType type) { }

	private void TryRemoveMarker() { }

	public override void Update() { }

}

