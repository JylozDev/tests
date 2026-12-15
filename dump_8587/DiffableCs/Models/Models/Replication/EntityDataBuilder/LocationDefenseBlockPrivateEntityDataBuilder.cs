namespace Models.Replication.EntityDataBuilder;

public class LocationDefenseBlockPrivateEntityDataBuilder : IEntityDataBuilder
{
	private readonly LocationDescription _location; //Field offset: 0x10

	public LocationDefenseBlockPrivateEntityDataBuilder(LocationDescription location) { }

	public override IData Build(int id) { }

}

