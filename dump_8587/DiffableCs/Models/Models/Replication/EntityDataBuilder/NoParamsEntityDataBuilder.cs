namespace Models.Replication.EntityDataBuilder;

public class NoParamsEntityDataBuilder : IEntityDataBuilder
{
	private readonly Func<IData> _build; //Field offset: 0x10

	public NoParamsEntityDataBuilder(Func<IData> build) { }

	public override IData Build(int id) { }

}

