namespace Utils.GlobalWind;

[IsReadOnly]
public struct WindState
{
	public readonly float StartTime; //Field offset: 0x0
	private readonly float _duration; //Field offset: 0x4
	private readonly float _startWindStrength; //Field offset: 0x8
	private readonly float _endWindStrength; //Field offset: 0xC
	private readonly float2 _windDirection; //Field offset: 0x10

	public WindState(float startTime, float duration, float startWindStrength, float endWindStrength, float2 windDirection) { }

	public void Evaluate(float timeInTimeline, out float windStrength, out float2 windDirection) { }

}

