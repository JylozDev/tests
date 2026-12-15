namespace ClientCore.Time.TimeUpdateEventsModel;

public class TimeUpdateEventsModel : ITimeUpdateEventsModel
{
	private readonly IEventsSet<TimeUpdateData> _eventsSet; //Field offset: 0x10

	public override int Count
	{
		 get { } //Length: 70
	}

	public TimeUpdateEventsModel() { }

	public override void Add(long serverRealTs, long tickIndex, long clientReceiveTs) { }

	public override void Clear() { }

	public override int get_Count() { }

	public override TimeUpdateData GetEvent(int index) { }

}

