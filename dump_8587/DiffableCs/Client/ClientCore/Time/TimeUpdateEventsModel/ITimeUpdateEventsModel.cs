namespace ClientCore.Time.TimeUpdateEventsModel;

public interface ITimeUpdateEventsModel
{

	public int Count
	{
		 get { } //Length: 0
	}

	public void Add(long serverRealTs, long tickIndex, long clientReceiveTs) { }

	public void Clear() { }

	public int get_Count() { }

	public TimeUpdateData GetEvent(int index) { }

}

