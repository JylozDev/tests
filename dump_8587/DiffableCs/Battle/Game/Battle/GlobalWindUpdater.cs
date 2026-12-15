namespace Game.Battle;

public class GlobalWindUpdater : IUpdater
{
	private readonly GlobalWindController _globalWindController; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18

	public GlobalWindUpdater(GlobalWindController globalWindController, int seed, INow now) { }

	public override void Update() { }

}

