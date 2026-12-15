namespace Models.Replication.EntityStreamReader;

public class LocationDefenseBlockEntityStreamReader : LocationEntityStreamReader<LocationDefenseBlockDescription>
{

	public LocationDefenseBlockEntityStreamReader(ReadOnlyEnum<LocationDefenseBlockDescription> enum) { }

	protected virtual int GetEntityId(LocationDefenseBlockDescription description) { }

}

