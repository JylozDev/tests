namespace Models.Replication.EntityStreamReader;

public class LocationKinematicObjectsControllerEntityStreamReader : LocationEntityStreamReader<KinematicObjectsControllerEntityDescription>
{

	public LocationKinematicObjectsControllerEntityStreamReader(ReadOnlyEnum<KinematicObjectsControllerEntityDescription> enum) { }

	protected virtual int GetEntityId(KinematicObjectsControllerEntityDescription description) { }

}

