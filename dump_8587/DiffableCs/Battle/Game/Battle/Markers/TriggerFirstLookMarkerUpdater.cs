namespace Game.Battle.Markers;

public class TriggerFirstLookMarkerUpdater : IUpdater
{
	private readonly TriggerFirstLookMarkerModel _model; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly MarkerViewDescriptions _markerViewDescriptions; //Field offset: 0x20
	private readonly Vector3 _position; //Field offset: 0x28
	private readonly HashSet<Collider> _targetColliders; //Field offset: 0x38
	private readonly Marker _markerType; //Field offset: 0x40
	private readonly Func<Boolean> _shouldRemoveMarker; //Field offset: 0x48
	private RegisterDisposable _registerDisposable; //Field offset: 0x50
	private FirstLookMarkerUpdater _updater; //Field offset: 0x58

	public TriggerFirstLookMarkerUpdater(TriggerFirstLookMarkerModel model, BattleModel battleModel, MarkerViewDescriptions markerViewDescriptions, Vector3 position, HashSet<Collider> targetColliders, Marker markerType, IRegisterDisposable registerDisposable, Func<Boolean> shouldRemoveMarker = null) { }

	[CompilerGenerated]
	private void <.ctor>b__9_0() { }

	public override void Update() { }

}

