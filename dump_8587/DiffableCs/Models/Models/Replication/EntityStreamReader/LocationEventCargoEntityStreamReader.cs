namespace Models.Replication.EntityStreamReader;

public class LocationEventCargoEntityStreamReader : LocationEntityStreamReader<LocationEventCargoSpawnPointDescription>
{

	public LocationEventCargoEntityStreamReader(ReadOnlyEnum<LocationEventCargoSpawnPointDescription> enum) { }

	protected virtual int GetEntityId(LocationEventCargoSpawnPointDescription description) { }

}

