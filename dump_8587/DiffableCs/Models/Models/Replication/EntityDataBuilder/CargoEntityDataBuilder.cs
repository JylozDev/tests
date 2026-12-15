namespace Models.Replication.EntityDataBuilder;

public class CargoEntityDataBuilder : IEntityDataBuilder
{
	private readonly EntitiesParamsModel _paramsModel; //Field offset: 0x10

	public CargoEntityDataBuilder(EntitiesParamsModel paramsModel) { }

	public override IData Build(int id) { }

}

