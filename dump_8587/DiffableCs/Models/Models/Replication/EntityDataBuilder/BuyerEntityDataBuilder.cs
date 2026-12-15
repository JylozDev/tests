namespace Models.Replication.EntityDataBuilder;

public class BuyerEntityDataBuilder : IEntityDataBuilder
{
	private readonly LocationDescription _location; //Field offset: 0x10

	public BuyerEntityDataBuilder(LocationDescription location) { }

	public override IData Build(int id) { }

}

