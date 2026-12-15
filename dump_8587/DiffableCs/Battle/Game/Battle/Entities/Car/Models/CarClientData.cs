namespace Game.Battle.Entities.Car.Models;

public class CarClientData
{
	private readonly CarWheelClientData[] _wheels; //Field offset: 0x10
	[CompilerGenerated]
	private readonly VehiclePhysicsDataModel <PhysicsData>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly CarDriveInputModel <DriveInput>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CarHandBrakeInputModel <HandBrakeInput>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly CarBurnoutInputModel <BurnoutInput>k__BackingField; //Field offset: 0x30
	public float SteeringAngle; //Field offset: 0x38
	[CompilerGenerated]
	private readonly CarWheelClientData <FlWheel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly CarWheelClientData <FrWheel>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly CarWheelClientData <BlWheel>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly CarWheelClientData <BrWheel>k__BackingField; //Field offset: 0x58
	public bool IsBurnout; //Field offset: 0x60
	public bool IsWarped; //Field offset: 0x61

	public CarWheelClientData BlWheel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarWheelClientData BrWheel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarBurnoutInputModel BurnoutInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarDriveInputModel DriveInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarWheelClientData FlWheel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarWheelClientData FrWheel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarHandBrakeInputModel HandBrakeInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehiclePhysicsDataModel PhysicsData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarClientData() { }

	[CompilerGenerated]
	public CarWheelClientData get_BlWheel() { }

	[CompilerGenerated]
	public CarWheelClientData get_BrWheel() { }

	[CompilerGenerated]
	public CarBurnoutInputModel get_BurnoutInput() { }

	[CompilerGenerated]
	public CarDriveInputModel get_DriveInput() { }

	[CompilerGenerated]
	public CarWheelClientData get_FlWheel() { }

	[CompilerGenerated]
	public CarWheelClientData get_FrWheel() { }

	[CompilerGenerated]
	public CarHandBrakeInputModel get_HandBrakeInput() { }

	[CompilerGenerated]
	public VehiclePhysicsDataModel get_PhysicsData() { }

	public CarWheelClientData GetWheel(int index) { }

}

