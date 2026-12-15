namespace Models.Models.ShotEvents;

public class ShotEventsModel
{
	private readonly IEventsSet<ShotEventData> _eventsSet; //Field offset: 0x10

	public int Count
	{
		 get { } //Length: 70
	}

	public ShotEventsModel() { }

	public void Add(ShotEventType type, int shotOwnerEntityId, PhysicsBodyId colliderBodyId, in Vector3 sourcePosition, in Vector3 hitPosition) { }

	public void Clear() { }

	public int get_Count() { }

	public ShotEventData GetEvent(int index) { }

}

