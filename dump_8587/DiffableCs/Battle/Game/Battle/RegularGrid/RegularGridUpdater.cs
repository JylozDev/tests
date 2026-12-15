namespace Game.Battle.RegularGrid;

public class RegularGridUpdater : IUpdater
{
	private readonly RegularGridModel _model; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly List<Int32> _updaterIds; //Field offset: 0x20
	private int _cellX; //Field offset: 0x28
	private int _cellY; //Field offset: 0x2C

	public RegularGridUpdater(RegularGridModel model, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

