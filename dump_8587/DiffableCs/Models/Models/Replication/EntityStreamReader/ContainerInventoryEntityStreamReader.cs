namespace Models.Replication.EntityStreamReader;

public class ContainerInventoryEntityStreamReader : LocationEntityStreamReader<LocationContainerDescription>
{

	public ContainerInventoryEntityStreamReader(ReadOnlyEnum<LocationContainerDescription> enum) { }

	protected virtual int GetEntityId(LocationContainerDescription description) { }

}

