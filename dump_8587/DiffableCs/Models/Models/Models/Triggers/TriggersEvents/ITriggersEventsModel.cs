namespace Models.Models.Triggers.TriggersEvents;

public interface ITriggersEventsModel
{

	public void ClearAllTriggeredEvents() { }

	public void TryTriggerKinematicObjectsControllerTouchedByWheelEvent(int kinematicObjectsControllerEntityId, int eventSourceEntityId) { }

	public void TryTriggerKinematicObjectStateChangedEvent(int kinematicObjectEntityId) { }

}

