namespace Models.Data.SettingsOverride.Helicopters;

public class HelicopterChassisSettingsOverrideData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <OverrideEnabled>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Single> <FrictionAcceleration>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<Single> FrictionAcceleration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> OverrideEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HelicopterChassisSettingsOverrideData() { }

	[CompilerGenerated]
	public IPrimitiveData<Single> get_FrictionAcceleration() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_OverrideEnabled() { }

}

