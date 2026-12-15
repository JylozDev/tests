namespace Models.Messages;

public class CheatSetHelicopterEngineSettingsOverrideMessage : Message
{
	private readonly IPrimitiveData<HelicopterDescription> _helicopter; //Field offset: 0x20
	private readonly IPrimitiveData<Int64> _startDuration; //Field offset: 0x28
	private readonly IPrimitiveData<Int64> _stopDuration; //Field offset: 0x30
	private readonly IPrimitiveData<Single> _minNormalizedSpeedForHandling; //Field offset: 0x38

	public HelicopterDescription Helicopter
	{
		 get { } //Length: 70
	}

	public float MinNormalizedSpeedForHandling
	{
		 get { } //Length: 70
	}

	public long StartDuration
	{
		 get { } //Length: 70
	}

	public long StopDuration
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatSetHelicopterEngineSettingsOverrideMessage(HelicopterDescription helicopter, long startDuration, long stopDuration, float minNormalizedSpeedForHandling) { }

	public CheatSetHelicopterEngineSettingsOverrideMessage() { }

	public HelicopterDescription get_Helicopter() { }

	public float get_MinNormalizedSpeedForHandling() { }

	public long get_StartDuration() { }

	public long get_StopDuration() { }

	public virtual string get_Type() { }

}

