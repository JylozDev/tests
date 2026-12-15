namespace Game.Battle.Entities.DefenseBlock;

public class DefenseBlockStateViewUpdater : IUpdater
{
	private readonly IDefenseBlockView _view; //Field offset: 0x10
	private readonly DefenseBlockPublicModel _defenseBlock; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20

	public DefenseBlockStateViewUpdater(IDefenseBlockView view, DefenseBlockPublicModel defenseBlock, INow now) { }

	public override void Update() { }

}

