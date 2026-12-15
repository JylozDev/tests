namespace Models.Replication.EntityDataBuilder;

public class LocationEventCargoEntityDataBuilder : IEntityDataBuilder
{
	private readonly LocationDescription _location; //Field offset: 0x10

	public LocationEventCargoEntityDataBuilder(LocationDescription location) { }

	public override IData Build(int id) { }

}

