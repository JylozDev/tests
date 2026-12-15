namespace Models.Models.CarTransmissionSettingsOverride;

public class CarTransmissionSettingsOverrideModel
{
	private readonly CarTransmissionSettingsOverrideData _data; //Field offset: 0x10
	private int _dataVersion; //Field offset: 0x18
	private List<CarTransmissionGearDescription> _forwardGears; //Field offset: 0x20

	public float BrakeForceAcceleration
	{
		 get { } //Length: 79
	}

	public float DriveForceAcceleration
	{
		 get { } //Length: 79
	}

	public IReadOnlyList<CarTransmissionGearDescription> ForwardGears
	{
		 get { } //Length: 274
	}

	public long GearShiftCooldown
	{
		 get { } //Length: 79
	}

	public long GearShiftDuration
	{
		 get { } //Length: 79
	}

	public bool OverrideEnabled
	{
		 get { } //Length: 85
	}

	public float ReverseDriveForceAcceleration
	{
		 get { } //Length: 79
	}

	public CarTransmissionSettingsOverrideModel(CarTransmissionSettingsOverrideData data) { }

	private void AlignLocalVersionWithDataVersion() { }

	public float get_BrakeForceAcceleration() { }

	public float get_DriveForceAcceleration() { }

	public IReadOnlyList<CarTransmissionGearDescription> get_ForwardGears() { }

	public long get_GearShiftCooldown() { }

	public long get_GearShiftDuration() { }

	public bool get_OverrideEnabled() { }

	public float get_ReverseDriveForceAcceleration() { }

	public void SetOverrideData(Byte[] forwardGears, float driveForceAcceleration, float reverseDriveForceAcceleration, float brakeForceAcceleration, long gearShiftDuration, long gearShiftCooldown) { }

}

