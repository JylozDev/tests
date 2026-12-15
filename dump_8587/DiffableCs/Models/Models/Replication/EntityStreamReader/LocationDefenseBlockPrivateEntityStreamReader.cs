namespace Models.Replication.EntityStreamReader;

public class LocationDefenseBlockPrivateEntityStreamReader : LocationEntityStreamReader<LocationDefenseBlockDescription>
{

	public LocationDefenseBlockPrivateEntityStreamReader(ReadOnlyEnum<LocationDefenseBlockDescription> enum) { }

	protected virtual int GetEntityId(LocationDefenseBlockDescription description) { }

}

