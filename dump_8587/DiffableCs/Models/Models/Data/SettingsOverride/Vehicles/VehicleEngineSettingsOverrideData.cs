namespace Models.Data.SettingsOverride.Vehicles;

public class VehicleEngineSettingsOverrideData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <OverrideEnabled>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <StartDuration>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <StopDuration>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <MinNormalizedSpeedForHandling>k__BackingField; //Field offset: 0x38

	public IPrimitiveData<Single> MinNormalizedSpeedForHandling
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> OverrideEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> StartDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> StopDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleEngineSettingsOverrideData() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_MinNormalizedSpeedForHandling() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_OverrideEnabled() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_StartDuration() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_StopDuration() { }

}

