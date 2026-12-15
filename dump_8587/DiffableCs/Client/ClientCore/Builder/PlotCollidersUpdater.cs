namespace ClientCore.Builder;

public class PlotCollidersUpdater : IClientUpdater
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x10
	private readonly PlotSlotModel _plotSlotModel; //Field offset: 0x18
	private readonly LocationPlotSpotsModel _locationPlotSpotsModel; //Field offset: 0x20
	private readonly PlotGradeDescription _grade; //Field offset: 0x28
	private readonly CollidersIdData _collidersIdData; //Field offset: 0x30
	private bool _hasOwner; //Field offset: 0x38
	private int _spotIndex; //Field offset: 0x3C

	public PlotCollidersUpdater(PhysicsSceneModel physicsSceneModel, PlotSlotModel plotSlotModel, LocationPlotSpotsModel locationPlotSpotsModel) { }

	private void AddPlotColliders() { }

	private void RemovePlotColliders() { }

	public override void Update() { }

}

