namespace Game.Battle.Entities.Car.Models;

public class CarWheelsModel
{
	public readonly CarWheelModel[] ClientWheels; //Field offset: 0x10
	public readonly ICarWheelModel[] ServerWheels; //Field offset: 0x18
	[CompilerGenerated]
	private readonly CarWheelModel <FlWheelModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CarWheelModel <FrWheelModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly CarWheelModel <BlWheelModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly CarWheelModel <BrWheelModel>k__BackingField; //Field offset: 0x38
	private readonly Dictionary<ICarWheelModel, CarWheelModel> _wheels; //Field offset: 0x40

	public CarWheelModel BlWheelModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarWheelModel BrWheelModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarWheelModel FlWheelModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarWheelModel FrWheelModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarWheelsModel(ICarWheelsModel serverModelWheels) { }

	[CompilerGenerated]
	public CarWheelModel get_BlWheelModel() { }

	[CompilerGenerated]
	public CarWheelModel get_BrWheelModel() { }

	[CompilerGenerated]
	public CarWheelModel get_FlWheelModel() { }

	[CompilerGenerated]
	public CarWheelModel get_FrWheelModel() { }

	public CarWheelModel GetClientByServer(ICarWheelModel model) { }

}

