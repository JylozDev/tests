namespace Models.Models.CarWheelModel;

public class CarWheelModel : ICarWheelModel
{
	[CompilerGenerated]
	private readonly VehicleWheelDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly VehicleWheelSpringModel <SpringLength>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsTouchGround>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveModel<Byte> <GroundSurfaceType>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly VehicleWheelSlipRatioModel <SlipRatio>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly VehicleWheelSlipAngleModel <SlipAngle>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly CarWheelTickDataModel <TickData>k__BackingField; //Field offset: 0x40

	public override VehicleWheelDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IPrimitiveModel<Byte> GroundSurfaceType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IPrimitiveModel<Boolean> IsTouchGround
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override VehicleWheelSlipAngleModel SlipAngle
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override VehicleWheelSlipRatioModel SlipRatio
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override VehicleWheelSpringModel SpringLength
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override CarWheelTickDataModel TickData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CarWheelModel(CarWheelData data, VehicleWheelDescription description, VehicleSuspensionSettingsModel suspensionSettingsModel, CarTireFrictionSettingsModel frictionSettingsModel) { }

	[CompilerGenerated]
	public override VehicleWheelDescription get_Description() { }

	[CompilerGenerated]
	public override IPrimitiveModel<Byte> get_GroundSurfaceType() { }

	[CompilerGenerated]
	public override IPrimitiveModel<Boolean> get_IsTouchGround() { }

	[CompilerGenerated]
	public override VehicleWheelSlipAngleModel get_SlipAngle() { }

	[CompilerGenerated]
	public override VehicleWheelSlipRatioModel get_SlipRatio() { }

	[CompilerGenerated]
	public override VehicleWheelSpringModel get_SpringLength() { }

	[CompilerGenerated]
	public override CarWheelTickDataModel get_TickData() { }

}

