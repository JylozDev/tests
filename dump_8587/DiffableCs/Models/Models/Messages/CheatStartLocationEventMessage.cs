namespace Models.Messages;

public class CheatStartLocationEventMessage : Message
{
	private readonly IPrimitiveData<LocationEventDescription> _locationEventDescription; //Field offset: 0x20

	public LocationEventDescription RequestedLocationEvent
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatStartLocationEventMessage(LocationEventDescription locationEventDescription) { }

	public CheatStartLocationEventMessage() { }

	public LocationEventDescription get_RequestedLocationEvent() { }

	public virtual string get_Type() { }

}

