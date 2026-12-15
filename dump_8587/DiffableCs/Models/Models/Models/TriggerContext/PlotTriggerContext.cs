namespace Models.Models.TriggerContext;

public class PlotTriggerContext : ITriggerContext
{
	private readonly PlotBuildingKinematicEntitiesModel _plotBuildingKinematicEntitiesModel; //Field offset: 0x10

	public PlotTriggerContext(PlotBuildingKinematicEntitiesModel plotBuildingKinematicEntitiesModel) { }

	public override int GetKinematicObjectsController(int index) { }

}

