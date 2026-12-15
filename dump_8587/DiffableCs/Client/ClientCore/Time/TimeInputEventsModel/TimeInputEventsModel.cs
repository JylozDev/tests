namespace ClientCore.Time.TimeInputEventsModel;

public class TimeInputEventsModel : ITimeInputEventsModel
{
	private readonly IEventsSet<TimeInputData> _eventsSet; //Field offset: 0x10

	public override int Count
	{
		 get { } //Length: 70
	}

	public TimeInputEventsModel() { }

	public override void Add(long inputIndex, int inputBufferTime) { }

	public override void Clear() { }

	public override int get_Count() { }

	public override TimeInputData GetEvent(int index) { }

}

