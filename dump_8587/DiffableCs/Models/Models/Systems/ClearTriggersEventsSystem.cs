namespace Models.Systems;

public class ClearTriggersEventsSystem : IUpdateSystem
{
	private readonly ITriggersEventsModel _triggersEvents; //Field offset: 0x10

	public ClearTriggersEventsSystem(ITriggersEventsModel triggersEvents) { }

	public override void Update(ITick tick) { }

}

