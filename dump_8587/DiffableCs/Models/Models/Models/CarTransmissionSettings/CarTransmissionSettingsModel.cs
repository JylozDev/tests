namespace Models.Models.CarTransmissionSettings;

public class CarTransmissionSettingsModel
{
	private readonly CarTransmissionDescription _transmissionDescription; //Field offset: 0x10
	private readonly CarTransmissionSettingsOverrideModel _overrideModel; //Field offset: 0x18

	public float BrakeForceAcceleration
	{
		 get { } //Length: 203
	}

	public float DriveForceAcceleration
	{
		 get { } //Length: 203
	}

	public IReadOnlyList<CarTransmissionGearDescription> ForwardGears
	{
		 get { } //Length: 413
	}

	public long GearShiftCooldown
	{
		 get { } //Length: 202
	}

	public long GearShiftDuration
	{
		 get { } //Length: 202
	}

	public int LastGear
	{
		 get { } //Length: 159
	}

	public float ReverseDriveForceAcceleration
	{
		 get { } //Length: 203
	}

	public CarTransmissionSettingsModel(CarTransmissionDescription transmissionDescription, CarTransmissionSettingsOverrideModel overrideModel) { }

	public float get_BrakeForceAcceleration() { }

	public float get_DriveForceAcceleration() { }

	public IReadOnlyList<CarTransmissionGearDescription> get_ForwardGears() { }

	public long get_GearShiftCooldown() { }

	public long get_GearShiftDuration() { }

	public int get_LastGear() { }

	public float get_ReverseDriveForceAcceleration() { }

	public float GetShiftDownVelocityInGear(int gear, CarHandling handling) { }

	public float GetShiftUpVelocityInGear(int gear, CarHandling handling, CarUpgradesSettingsModel upgradesSettings, CarUpgradesSlotsModel upgradesSlots) { }

	public bool TryGetForwardGearDescription(int gear, out CarTransmissionGearDescription gearDescription) { }

}

