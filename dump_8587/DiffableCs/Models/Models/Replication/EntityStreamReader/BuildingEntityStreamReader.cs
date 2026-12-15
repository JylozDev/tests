namespace Models.Replication.EntityStreamReader;

public class BuildingEntityStreamReader : LocationEntityStreamReader<LocationBuildingDescription>
{

	public BuildingEntityStreamReader(ReadOnlyEnum<LocationBuildingDescription> enum) { }

	protected virtual int GetEntityId(LocationBuildingDescription description) { }

}

