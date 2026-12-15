namespace Models.Replication.EntityStreamReader;

public class BuyerInventoryEntityStreamReader : LocationEntityStreamReader<LocationBuyerDescription>
{

	public BuyerInventoryEntityStreamReader(ReadOnlyEnum<LocationBuyerDescription> enum) { }

	protected virtual int GetEntityId(LocationBuyerDescription description) { }

}

