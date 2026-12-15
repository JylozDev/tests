namespace Models.Replication.EntityDataBuilder;

public class BuildingEntityDataBuilder : IEntityDataBuilder
{
	private readonly LocationDescription _location; //Field offset: 0x10

	public BuildingEntityDataBuilder(LocationDescription location) { }

	public override IData Build(int id) { }

}

