namespace Models.Systems;

public class PrepareMovedEntitiesSystem : IUpdateSystem
{
	private readonly WorldTickData _worldTickData; //Field offset: 0x10

	public PrepareMovedEntitiesSystem(WorldTickData worldTickData) { }

	public override void Update(ITick tick) { }

}

