namespace Models.Replication.EntityDataBuilder;

public class ContainerEntityDataBuilder : IEntityDataBuilder
{
	private readonly LocationDescription _location; //Field offset: 0x10

	public ContainerEntityDataBuilder(LocationDescription location) { }

	public override IData Build(int id) { }

}

