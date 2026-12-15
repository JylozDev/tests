namespace Models.Replication.EntityDataBuilder;

public class RouletteEntityDataBuilder : IEntityDataBuilder
{
	private readonly LocationDescription _location; //Field offset: 0x10

	public RouletteEntityDataBuilder(LocationDescription location) { }

	public override IData Build(int id) { }

}

