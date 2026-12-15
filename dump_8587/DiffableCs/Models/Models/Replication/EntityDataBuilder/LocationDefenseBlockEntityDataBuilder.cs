namespace Models.Replication.EntityDataBuilder;

public class LocationDefenseBlockEntityDataBuilder : IEntityDataBuilder
{
	private readonly LocationDescription _location; //Field offset: 0x10

	public LocationDefenseBlockEntityDataBuilder(LocationDescription location) { }

	public override IData Build(int id) { }

}

