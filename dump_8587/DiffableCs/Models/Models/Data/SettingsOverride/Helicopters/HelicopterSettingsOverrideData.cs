namespace Models.Data.SettingsOverride.Helicopters;

public class HelicopterSettingsOverrideData : CompositeData
{
	[CompilerGenerated]
	private readonly HelicopterHandlingSettingsOverrideData <Handling>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly VehicleSuspensionSettingsOverrideData <Suspension>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly HelicopterChassisSettingsOverrideData <Chassis>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly VehicleEngineSettingsOverrideData <Engine>k__BackingField; //Field offset: 0x38

	public HelicopterChassisSettingsOverrideData Chassis
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleEngineSettingsOverrideData Engine
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HelicopterHandlingSettingsOverrideData Handling
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleSuspensionSettingsOverrideData Suspension
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HelicopterSettingsOverrideData() { }

	[CompilerGenerated]
	public HelicopterChassisSettingsOverrideData get_Chassis() { }

	[CompilerGenerated]
	public VehicleEngineSettingsOverrideData get_Engine() { }

	[CompilerGenerated]
	public HelicopterHandlingSettingsOverrideData get_Handling() { }

	[CompilerGenerated]
	public VehicleSuspensionSettingsOverrideData get_Suspension() { }

}

