namespace Models.Models.BreakableColliderBreakEvents;

public class BreakableColliderBreakEventsModel
{
	private readonly IEventsSet<BreakableColliderBreakEventData> _eventsSet; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 70
	}

	public BreakableColliderBreakEventsModel() { }

	public void Add(int breakInitiatorEntityId, int breakableColliderIndex) { }

	public void Clear() { }

	public int get_Count() { }

	public BreakableColliderBreakEventData GetEvent(int index) { }

}

