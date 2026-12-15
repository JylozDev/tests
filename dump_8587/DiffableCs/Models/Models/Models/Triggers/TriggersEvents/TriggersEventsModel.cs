namespace Models.Models.Triggers.TriggersEvents;

public class TriggersEventsModel : ITriggersEventsModel
{
	private readonly List<ValueTuple`2<LocationTriggerDescription, TriggerEventBlackboardData>> _triggeredCollection; //Field offset: 0x10
	private readonly Dictionary<Int32, TriggerEventData> _kinematicObjectStateChangedEvents; //Field offset: 0x18
	private readonly Dictionary<Int32, TriggerEventData> _kinematicObjectsControllerTouchedByWheelEvents; //Field offset: 0x20
	private readonly List<TriggerEventData> _triggeredEventsData; //Field offset: 0x28

	public TriggersEventsModel(List<ValueTuple`2<LocationTriggerDescription, TriggerEventBlackboardData>> triggeredCollection) { }

	private void AddTriggerEvent(Dictionary<Int32, TriggerEventData> triggerEvents, LocationTriggerDescription trigger, int id) { }

	public override void ClearAllTriggeredEvents() { }

	public void RegisterEvent(LocationTriggerDescription trigger) { }

	private void RemoveTriggerEvent(Dictionary<Int32, TriggerEventData> triggerEvents, LocationTriggerDescription trigger, int id) { }

	private void TriggerEvent(TriggerEventData eventData) { }

	public override void TryTriggerKinematicObjectsControllerTouchedByWheelEvent(int kinematicObjectsControllerEntityId, int eventSourceEntityId) { }

	public override void TryTriggerKinematicObjectStateChangedEvent(int kinematicObjectEntityId) { }

	public void UnregisterEvent(LocationTriggerDescription trigger) { }

}

