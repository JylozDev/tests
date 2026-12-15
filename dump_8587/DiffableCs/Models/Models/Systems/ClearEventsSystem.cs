namespace Models.Systems;

public class ClearEventsSystem : System<EventsModel>
{

	public ClearEventsSystem() { }

	protected virtual void Tick(ITick tick) { }

}

