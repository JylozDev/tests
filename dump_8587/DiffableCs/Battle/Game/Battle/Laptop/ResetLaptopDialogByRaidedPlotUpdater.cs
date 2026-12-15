namespace Game.Battle.Laptop;

public class ResetLaptopDialogByRaidedPlotUpdater : IUpdater
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x10
	private readonly IScreenModel _screenModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly NPCDescription _description; //Field offset: 0x28
	private readonly int _entityId; //Field offset: 0x30

	public ResetLaptopDialogByRaidedPlotUpdater(WorldEntitiesModel worldEntitiesModel, LaptopDialogModel laptopDialogModel, LocationNpcDescription description, INow now) { }

	public override void Update() { }

}

