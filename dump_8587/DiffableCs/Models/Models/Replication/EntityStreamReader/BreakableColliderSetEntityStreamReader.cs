namespace Models.Replication.EntityStreamReader;

public class BreakableColliderSetEntityStreamReader : LocationEntityStreamReader<BreakableColliderSetDescription>
{

	public BreakableColliderSetEntityStreamReader(ReadOnlyEnum<BreakableColliderSetDescription> enum) { }

	protected virtual int GetEntityId(BreakableColliderSetDescription description) { }

}

