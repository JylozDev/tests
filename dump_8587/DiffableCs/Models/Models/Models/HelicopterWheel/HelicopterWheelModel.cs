namespace Models.Models.HelicopterWheel;

public class HelicopterWheelModel
{
	private readonly VehicleWheelDescription _description; //Field offset: 0x10
	[CompilerGenerated]
	private readonly VehicleWheelSpringModel <SpringLength>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly HelicopterWheelTickDataModel <TickData>k__BackingField; //Field offset: 0x20

	public bool IsForward
	{
		 get { } //Length: 27
	}

	public bool IsLeft
	{
		 get { } //Length: 27
	}

	public Vector3 LinkLocalOffsetFromCenterOfMass
	{
		 get { } //Length: 41
	}

	public VehicleWheelSpringModel SpringLength
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HelicopterWheelTickDataModel TickData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HelicopterWheelModel(HelicopterWheelData data, VehicleWheelDescription description, VehicleSuspensionSettingsModel settings) { }

	public bool get_IsForward() { }

	public bool get_IsLeft() { }

	public Vector3 get_LinkLocalOffsetFromCenterOfMass() { }

	[CompilerGenerated]
	public VehicleWheelSpringModel get_SpringLength() { }

	[CompilerGenerated]
	public HelicopterWheelTickDataModel get_TickData() { }

}

