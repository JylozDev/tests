namespace Models.Replication.EntityDataBuilder;

public class MetalDetectorEntityDataBuilder : IEntityDataBuilder
{
	private readonly LocationDescription _location; //Field offset: 0x10

	public MetalDetectorEntityDataBuilder(LocationDescription location) { }

	public override IData Build(int id) { }

}

