namespace ClientCore.Utils.SmoothValue;

public class SmoothValue : ISmoothValue
{
	private readonly INow _now; //Field offset: 0x10
	private readonly float _valueChangeSpeed; //Field offset: 0x18
	private long _currentValue; //Field offset: 0x20
	private long _targetValue; //Field offset: 0x28
	private long _ts; //Field offset: 0x30

	public override long Value
	{
		 get { } //Length: 5
	}

	public SmoothValue(INow now, long startValue, float valueChangeSpeed) { }

	public override long get_Value() { }

	private void InnerUpdate() { }

	public override void Reset() { }

	public override void Reset(long startValue) { }

	public override void Update(long targetValue) { }

	public override void Update() { }

}

