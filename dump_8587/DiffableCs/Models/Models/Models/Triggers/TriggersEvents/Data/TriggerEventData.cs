namespace Models.Models.Triggers.TriggersEvents.Data;

public class TriggerEventData
{
	public bool IsTriggered; //Field offset: 0x10
	public readonly HashSet<LocationTriggerDescription> Triggers; //Field offset: 0x18
	public readonly TriggerEventBlackboardData Blackboard; //Field offset: 0x20

	public TriggerEventData() { }

	public void Clear() { }

}

