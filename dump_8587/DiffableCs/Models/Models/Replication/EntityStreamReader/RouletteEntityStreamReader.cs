namespace Models.Replication.EntityStreamReader;

public class RouletteEntityStreamReader : LocationEntityStreamReader<LocationRouletteDescription>
{

	public RouletteEntityStreamReader(ReadOnlyEnum<LocationRouletteDescription> enum) { }

	protected virtual int GetEntityId(LocationRouletteDescription description) { }

}

