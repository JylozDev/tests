namespace Models.Replication.EntityStreamReader;

public class CashLootNodeEntityStreamReader : LocationEntityStreamReader<LocationCashLootNodeDescription>
{

	public CashLootNodeEntityStreamReader(ReadOnlyEnum<LocationCashLootNodeDescription> enum) { }

	protected virtual int GetEntityId(LocationCashLootNodeDescription description) { }

}

