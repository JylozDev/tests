namespace ClientCore.Time.TimeInputEventsModel;

public interface ITimeInputEventsModel
{

	public int Count
	{
		 get { } //Length: 0
	}

	public void Add(long inputIndex, int inputBufferTime) { }

	public void Clear() { }

	public int get_Count() { }

	public TimeInputData GetEvent(int index) { }

}

