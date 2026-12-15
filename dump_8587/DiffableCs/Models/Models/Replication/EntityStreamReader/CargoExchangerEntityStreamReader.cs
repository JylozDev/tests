namespace Models.Replication.EntityStreamReader;

public class CargoExchangerEntityStreamReader : LocationEntityStreamReader<LocationCargoExchangerDescription>
{

	public CargoExchangerEntityStreamReader(ReadOnlyEnum<LocationCargoExchangerDescription> enum) { }

	protected virtual int GetEntityId(LocationCargoExchangerDescription description) { }

}

