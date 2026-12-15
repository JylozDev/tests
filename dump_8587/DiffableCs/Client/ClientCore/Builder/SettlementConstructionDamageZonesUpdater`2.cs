namespace ClientCore.Builder;

public class SettlementConstructionDamageZonesUpdater : IClientUpdater
{
	private readonly TModel _model; //Field offset: 0x0
	private readonly Vector3 _slotPosition; //Field offset: 0x0
	private readonly Quaternion _slotOrientation; //Field offset: 0x0
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x0
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x0
	private readonly LocationPlotSpotsModel _locationPlotSpotsModel; //Field offset: 0x0
	private readonly Func<TModel, TValue> _getValueFunc; //Field offset: 0x0
	private readonly Func<TValue, IReadOnlyList`1<DamageZoneDescription>> _damageZonesFunc; //Field offset: 0x0
	private readonly IReadOnlyList<DamageZoneModel> _damageZones; //Field offset: 0x0
	private TValue _oldValue; //Field offset: 0x0
	private int _spotIndex; //Field offset: 0x0

	public SettlementConstructionDamageZonesUpdater`2(TModel model, Vector3 slotPosition, Quaternion slotOrientation, PlotSlotModel plotSlotModel, PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel, LocationPlotSpotsModel locationPlotSpotsModel, Func<TModel, TValue> getValueFunc, Func<TValue, IReadOnlyList`1<DamageZoneDescription>> damageZonesFunc, IReadOnlyList<DamageZoneModel> damageZones) { }

	private void Add(TValue description) { }

	private void Remove(TValue description) { }

	public override void Update() { }

}

