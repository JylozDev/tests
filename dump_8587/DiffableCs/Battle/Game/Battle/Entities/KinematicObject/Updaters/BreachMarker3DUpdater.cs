namespace Game.Battle.Entities.KinematicObject.Updaters;

public class BreachMarker3DUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly Markers3DModel _markers3DModel; //Field offset: 0x18
	private readonly BreachStateEntityModel _breachModel; //Field offset: 0x20
	private readonly HashSet<Collider> _viewColliders; //Field offset: 0x28
	private readonly Transform _parent; //Field offset: 0x30
	private readonly bool _isVehicle; //Field offset: 0x38
	private Marker3DBreachModel _breachMarkerModel; //Field offset: 0x40
	private bool _isActive; //Field offset: 0x48

	public BreachMarker3DUpdater(BattleModel battleModel, BreachStateEntityModel breachModel, HashSet<Collider> viewColliders, Transform parent, bool isVehicle, IRegisterDisposable disposable) { }

	private void CreateMarker() { }

	private void RemoveMarker() { }

	public override void Update() { }

}

