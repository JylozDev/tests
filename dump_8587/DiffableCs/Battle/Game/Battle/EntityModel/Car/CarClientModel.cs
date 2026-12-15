namespace Game.Battle.EntityModel.Car;

public class CarClientModel : VehicleClientModel
{
	private readonly CarModel _serverModel; //Field offset: 0x48
	[CompilerGenerated]
	private readonly CarClientData <ClientData>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <IsPlayerInsideCar>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly CarAxleClientModel <ForwardAxle>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly CarAxleClientModel <BackwardAxle>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly CarEngineModel <CarEngineModel>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private float <Speed>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Vector3 <PreviousPosition>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	private long <PreviousPositionTs>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private Vector3 <Velocity>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly CarWheelsModel <WheelsModel>k__BackingField; //Field offset: 0xA0

	public CarAxleClientModel BackwardAxle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarEngineModel CarEngineModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarClientData ClientData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarDescription Description
	{
		 get { } //Length: 27
	}

	public CarAxleClientModel ForwardAxle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Id
	{
		 get { } //Length: 26
	}

	public bool IsPlayerInsideCar
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsSirenModelEnabled
	{
		 get { } //Length: 41
	}

	public Vector3 PreviousPosition
	{
		[CompilerGenerated]
		 get { } //Length: 22
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public long PreviousPositionTs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public float Speed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public Vector3 Velocity
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 22
	}

	public CarWheelsModel WheelsModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CarClientModel(CarModel serverModel) { }

	[CompilerGenerated]
	public CarAxleClientModel get_BackwardAxle() { }

	[CompilerGenerated]
	public CarEngineModel get_CarEngineModel() { }

	[CompilerGenerated]
	public CarClientData get_ClientData() { }

	public CarDescription get_Description() { }

	[CompilerGenerated]
	public CarAxleClientModel get_ForwardAxle() { }

	public int get_Id() { }

	[CompilerGenerated]
	public bool get_IsPlayerInsideCar() { }

	public bool get_IsSirenModelEnabled() { }

	[CompilerGenerated]
	public Vector3 get_PreviousPosition() { }

	[CompilerGenerated]
	public long get_PreviousPositionTs() { }

	[CompilerGenerated]
	public float get_Speed() { }

	[CompilerGenerated]
	public Vector3 get_Velocity() { }

	[CompilerGenerated]
	public CarWheelsModel get_WheelsModel() { }

	public bool IsCarOnGroundByClientData() { }

	public bool IsCarOnGroundByServerData() { }

	[CompilerGenerated]
	public void set_IsPlayerInsideCar(bool value) { }

	[CompilerGenerated]
	public void set_PreviousPosition(Vector3 value) { }

	[CompilerGenerated]
	public void set_PreviousPositionTs(long value) { }

	[CompilerGenerated]
	public void set_Speed(float value) { }

	[CompilerGenerated]
	public void set_Velocity(Vector3 value) { }

}

