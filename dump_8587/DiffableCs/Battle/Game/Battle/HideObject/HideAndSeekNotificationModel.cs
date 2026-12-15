namespace Game.Battle.HideObject;

public class HideAndSeekNotificationModel
{
	private readonly Queue<LocationHideObjectDescription> _startedLocationDescriptions; //Field offset: 0x10
	private readonly Queue<LocationHideObjectDescription> _stoppedLocationDescriptions; //Field offset: 0x18

	public bool IsEmptyStartedHide
	{
		 get { } //Length: 64
	}

	public bool IsEmptyStoppedHide
	{
		 get { } //Length: 64
	}

	public HideAndSeekNotificationModel() { }

	public LocationHideObjectDescription DequeueStartedHidingObject() { }

	public LocationHideObjectDescription DequeueStoppedHidingObject() { }

	public void EnqueueStartedHidingObject(LocationHideObjectDescription locationHideObjectDescription) { }

	public void EnqueueStoppedHidingObject(LocationHideObjectDescription locationHideObjectDescription) { }

	public bool get_IsEmptyStartedHide() { }

	public bool get_IsEmptyStoppedHide() { }

}

