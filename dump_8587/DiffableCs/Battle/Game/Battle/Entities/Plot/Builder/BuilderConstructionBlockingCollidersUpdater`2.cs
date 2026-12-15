namespace Game.Battle.Entities.Plot.Builder;

public class BuilderConstructionBlockingCollidersUpdater : IUpdater
{
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x0
	private readonly IPrimitiveModel<Boolean> _blockingColliderFlagModel; //Field offset: 0x0
	private readonly TModel _model; //Field offset: 0x0
	private readonly Func<TModel, TValue> _getValueFunc; //Field offset: 0x0
	private readonly Func<TValue, BoxColliderDescription[]> _blockingCollidersFunc; //Field offset: 0x0
	private readonly PlotConstructionSlotDescription _plotConstructionSlotDescription; //Field offset: 0x0
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x0
	private readonly LocationPlotSpotsModel _locationPlotSpotsModel; //Field offset: 0x0
	private bool _isBlockingColliderActive; //Field offset: 0x0
	private int _spotIndex; //Field offset: 0x0
	private bool _hasOwner; //Field offset: 0x0
	private TValue _oldDescription; //Field offset: 0x0
	private readonly List<PhysicsBodyId> _bodies; //Field offset: 0x0

	public BuilderConstructionBlockingCollidersUpdater`2(PlotSlotModel plotSlotModel, IPrimitiveModel<Boolean> blockingColliderFlagModel, TModel model, Func<TModel, TValue> getValueFunc, Func<TValue, BoxColliderDescription[]> blockingCollidersFunc, PlotConstructionSlotDescription plotConstructionSlotDescription, PhysicsSceneModel physicsSceneModel, LocationPlotSpotsModel locationPlotSpotsModel) { }

	private void AddBlockingCollider(TValue description) { }

	private void RemoveBlockingCollider() { }

	public override void Update() { }

}

