namespace Models.Replication.EntityStreamReader;

public class BuyerEntityStreamReader : LocationEntityStreamReader<LocationBuyerDescription>
{

	public BuyerEntityStreamReader(ReadOnlyEnum<LocationBuyerDescription> enum) { }

	protected virtual int GetEntityId(LocationBuyerDescription description) { }

}

