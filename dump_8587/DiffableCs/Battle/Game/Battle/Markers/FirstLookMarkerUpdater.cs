namespace Game.Battle.Markers;

public class FirstLookMarkerUpdater : IUpdater
{
	protected readonly MarkerViewDescriptions _markerViewDescriptions; //Field offset: 0x10
	private readonly Vector3 _position; //Field offset: 0x18
	private readonly HashSet<Collider> _targetColliders; //Field offset: 0x28
	private readonly Marker _markerType; //Field offset: 0x30
	protected readonly INow _now; //Field offset: 0x38
	private readonly MarkersModel _markers; //Field offset: 0x40
	private readonly Func<Boolean> _shouldRemoveMarker; //Field offset: 0x48
	private readonly bool _glowAnimation; //Field offset: 0x50
	private IFirstLookMarkerModel _markerModel; //Field offset: 0x58
	private bool _isVisible; //Field offset: 0x60

	public FirstLookMarkerUpdater(BattleModel battleModel, MarkerViewDescriptions markerViewDescriptions, Vector3 position, HashSet<Collider> targetColliders, Marker markerType, IRegisterDisposable registerDisposable, Func<Boolean> shouldRemoveMarker = null, bool glowAnimation = false) { }

	private void AddMarker() { }

	protected override IFirstLookMarkerModel CreateMarkerModel(Vector3 position, HashSet<Collider> targetColliders, Marker markerType) { }

	private void RemoveMarker() { }

	public override void Update() { }

}

