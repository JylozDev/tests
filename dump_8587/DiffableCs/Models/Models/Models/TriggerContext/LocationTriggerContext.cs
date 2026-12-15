namespace Models.Models.TriggerContext;

public class LocationTriggerContext : ITriggerContext
{
	private readonly ReadOnlyEnum<KinematicObjectsControllerEntityDescription> _kinematicObjectsControllers; //Field offset: 0x10

	public LocationTriggerContext(LocationDescription location) { }

	public override int GetKinematicObjectsController(int index) { }

}

