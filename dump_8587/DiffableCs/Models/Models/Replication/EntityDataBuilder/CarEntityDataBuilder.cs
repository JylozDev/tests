namespace Models.Replication.EntityDataBuilder;

public class CarEntityDataBuilder : IEntityDataBuilder
{
	private readonly EntitiesParamsModel _paramsModel; //Field offset: 0x10

	public CarEntityDataBuilder(EntitiesParamsModel paramsModel) { }

	public override IData Build(int id) { }

}

