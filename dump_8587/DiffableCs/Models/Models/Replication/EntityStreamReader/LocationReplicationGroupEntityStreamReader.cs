namespace Models.Replication.EntityStreamReader;

public class LocationReplicationGroupEntityStreamReader : LocationEntityStreamReader<LocationReplicationGroupDescription>
{

	public LocationReplicationGroupEntityStreamReader(ReadOnlyEnum<LocationReplicationGroupDescription> enum) { }

	protected virtual int GetEntityId(LocationReplicationGroupDescription description) { }

}

