namespace Game.Battle;

public class LODControllerUpdater : IUpdater
{
	private readonly HashSet<ValueTuple`2<LODRule, LODUpdater>> _controllerModel; //Field offset: 0x10

	public LODControllerUpdater(HashSet<ValueTuple`2<LODRule, LODUpdater>> controllerModel) { }

	public override void Update() { }

}

