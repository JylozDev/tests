namespace Models.Replication.EntityDataBuilder;

public class KinematicObjectsControllerEntityDataBuilder : IEntityDataBuilder
{
	private readonly LocationDescription _location; //Field offset: 0x10

	public KinematicObjectsControllerEntityDataBuilder(LocationDescription location) { }

	public override IData Build(int id) { }

}

