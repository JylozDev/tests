namespace Models.Replication.EntityStreamReader;

public class DoorEntityStreamReader : LocationEntityStreamReader<LocationDoorDescription>
{

	public DoorEntityStreamReader(ReadOnlyEnum<LocationDoorDescription> enum) { }

	protected virtual int GetEntityId(LocationDoorDescription description) { }

}

