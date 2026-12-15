namespace Models.Replication.EntityDataBuilder;

public class CargoExchangerEntityDataBuilder : IEntityDataBuilder
{
	private readonly LocationDescription _location; //Field offset: 0x10

	public CargoExchangerEntityDataBuilder(LocationDescription location) { }

	public override IData Build(int id) { }

}

