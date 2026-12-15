namespace ClientCore.Builder;

public class PlotConstructionBlockingColliderUpdater : IClientUpdater
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x18
	private readonly LocationPlotSpotsModel _locationPlotSpotsModel; //Field offset: 0x20
	private bool _isBlockingColliderActive; //Field offset: 0x28
	private bool _isLocked; //Field offset: 0x29
	private int _spotIndex; //Field offset: 0x2C
	private bool _hasOwner; //Field offset: 0x30
	private readonly List<PhysicsBodyId> _blockingBodyIds; //Field offset: 0x38

	public PlotConstructionBlockingColliderUpdater(PhysicsSceneModel physicsSceneModel, PlotSlotModel plotSlotModel, LocationPlotSpotsModel locationPlotSpotsModel) { }

	private void AddBlockingCollider(PlotSchemeDescription plotSchemeDescription) { }

	private void RemoveBlockingCollider() { }

	public override void Update() { }

}

