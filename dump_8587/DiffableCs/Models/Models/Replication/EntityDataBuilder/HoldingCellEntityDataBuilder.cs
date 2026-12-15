namespace Models.Replication.EntityDataBuilder;

public class HoldingCellEntityDataBuilder : IEntityDataBuilder
{
	private readonly LocationDescription _location; //Field offset: 0x10

	public HoldingCellEntityDataBuilder(LocationDescription location) { }

	public override IData Build(int id) { }

}

