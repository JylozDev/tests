namespace ClientCore.Time.TimeBuffer.Model;

public interface ITimeBufferModel
{

	public float AverageTime
	{
		 get { } //Length: 0
	}

	public long BufferSize
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public long MaxBufferSize
	{
		 get { } //Length: 0
	}

	public long MinBufferSize
	{
		 get { } //Length: 0
	}

	public long RecalcTs
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public long Step
	{
		 get { } //Length: 0
	}

	public long TargetTime
	{
		 get { } //Length: 0
	}

	public void AddTime(int time) { }

	public float get_AverageTime() { }

	public long get_BufferSize() { }

	public long get_MaxBufferSize() { }

	public long get_MinBufferSize() { }

	public long get_RecalcTs() { }

	public long get_Step() { }

	public long get_TargetTime() { }

	public float GetDeviation(float averageTime) { }

	public void Reset() { }

	public void set_BufferSize(long value) { }

	public void set_RecalcTs(long value) { }

	public bool TryGetAverageTime(out float averageTime) { }

}

