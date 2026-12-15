namespace Models.Models.CarTransmission;

public class CarTransmissionModel
{
	private readonly CarTransmissionData _data; //Field offset: 0x10
	private readonly CarTransmissionSettingsModel _settings; //Field offset: 0x18

	public int Gear
	{
		 get { } //Length: 79
		 set { } //Length: 133
	}

	public long GearShiftOverTs
	{
		 get { } //Length: 79
	}

	public bool IsGearShiftInProcess
	{
		 get { } //Length: 79
	}

	public bool IsNeutralGear
	{
		 get { } //Length: 79
	}

	public bool IsReverseGear
	{
		 get { } //Length: 150
	}

	public CarTransmissionModel(CarTransmissionData data, CarTransmissionSettingsModel settings) { }

	public int get_Gear() { }

	public long get_GearShiftOverTs() { }

	public bool get_IsGearShiftInProcess() { }

	public bool get_IsNeutralGear() { }

	public bool get_IsReverseGear() { }

	public bool IsGearShiftOnCooldown(long now) { }

	public void set_Gear(int value) { }

	public void StartGearShiftProcess(long now) { }

	public void StopGearShiftProcess() { }

}

