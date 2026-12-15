namespace Models.Replication.EntityDataBuilder;

public class DoorEntityDataBuilder : IEntityDataBuilder
{
	private readonly LocationDescription _location; //Field offset: 0x10

	public DoorEntityDataBuilder(LocationDescription location) { }

	public override IData Build(int id) { }

}

