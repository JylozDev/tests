namespace Models.Replication.EntityDataBuilder;

public class PlotKinematicObjectsControllerDataBuilder : IEntityDataBuilder
{
	private readonly SettlementModel _settlementModel; //Field offset: 0x10
	private readonly EntitiesParamsModel _paramsModel; //Field offset: 0x18

	public PlotKinematicObjectsControllerDataBuilder(SettlementModel settlementModel, EntitiesParamsModel paramsModel) { }

	public override IData Build(int id) { }

}

