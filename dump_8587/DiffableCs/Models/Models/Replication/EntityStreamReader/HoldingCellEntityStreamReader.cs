namespace Models.Replication.EntityStreamReader;

public class HoldingCellEntityStreamReader : LocationEntityStreamReader<HoldingCellEntityDescription>
{

	public HoldingCellEntityStreamReader(ReadOnlyEnum<HoldingCellEntityDescription> enum) { }

	protected virtual int GetEntityId(HoldingCellEntityDescription description) { }

}

