namespace Models.Models.PlotBuildingKinematicEntities;

public class PlotBuildingKinematicEntitiesModel
{
	private readonly List<Int32> _kinematicObjectsControllers; //Field offset: 0x10
	private readonly List<LocationTriggerDescription> _triggers; //Field offset: 0x18

	public IEnumerable<Int32> KinematicObjectsControllers
	{
		 get { } //Length: 5
	}

	public IEnumerable<LocationTriggerDescription> Triggers
	{
		 get { } //Length: 5
	}

	public PlotBuildingKinematicEntitiesModel() { }

	public void AddKinematicObjectsController(int id) { }

	public void AddTrigger(LocationTriggerDescription trigger) { }

	public void Clear() { }

	public IEnumerable<Int32> get_KinematicObjectsControllers() { }

	public IEnumerable<LocationTriggerDescription> get_Triggers() { }

	public int GetKinematicObjectsController(int index) { }

}

