namespace Models.Models.EntityIdGenerator;

public class EntityIdGenerator : IEntityIdGenerator
{
	private int _id; //Field offset: 0x10

	public EntityIdGenerator(int startEntityId) { }

	public override int Generate() { }

}

