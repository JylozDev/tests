namespace Models.Models.TimeEffect;

public class TimeEffectModel
{
	private readonly IPrimitiveData<TimeEffectDescription> _effect; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _startTs; //Field offset: 0x18
	private long _tickEndTs; //Field offset: 0x20

	public TimeEffectDescription Effect
	{
		 get { } //Length: 70
	}

	public long EndTs
	{
		 get { } //Length: 131
	}

	public bool IsActive
	{
		 get { } //Length: 83
	}

	public long TickEndTs
	{
		 get { } //Length: 5
	}

	public TimeEffectModel(TimeEffectData data) { }

	public TimeEffectDescription get_Effect() { }

	public long get_EndTs() { }

	public bool get_IsActive() { }

	public long get_TickEndTs() { }

	public void Start(TimeEffectDescription effect, long now) { }

	public void Stop() { }

	public void Tick() { }

}

