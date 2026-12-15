namespace Models.Data.TimeEffect;

public class TimeEffectData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<TimeEffectDescription> <Effect>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <StartTs>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<TimeEffectDescription> Effect
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> StartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimeEffectData() { }

	[CompilerGenerated]
	public IPrimitiveData<TimeEffectDescription> get_Effect() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_StartTs() { }

}

