namespace ClientCore.Utils.SmoothValue;

public interface ISmoothValue
{

	public long Value
	{
		 get { } //Length: 0
	}

	public long get_Value() { }

	public void Reset() { }

	public void Reset(long startValue) { }

	public void Update(long targetValue) { }

	public void Update() { }

}

