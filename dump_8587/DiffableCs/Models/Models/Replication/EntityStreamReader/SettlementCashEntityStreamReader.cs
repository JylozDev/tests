namespace Models.Replication.EntityStreamReader;

public class SettlementCashEntityStreamReader : IEntityStreamReader
{
	private readonly int _entityId; //Field offset: 0x10

	public SettlementCashEntityStreamReader(LocationSettlementCashDescription description) { }

	public override bool TryReadWithoutParams(IBinaryReadStream stream, out int entityId) { }

	public override bool TryReadWithParams(IBinaryReadStream stream, out int entityId) { }

}

