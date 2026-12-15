namespace Models.Replication.EntityStreamReader;

public class ContainerEntityStreamReader : LocationEntityStreamReader<LocationContainerDescription>
{

	public ContainerEntityStreamReader(ReadOnlyEnum<LocationContainerDescription> enum) { }

	protected virtual int GetEntityId(LocationContainerDescription description) { }

}

