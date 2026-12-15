namespace Models.Models.CarWheelModel;

public interface ICarWheelModel
{

	public VehicleWheelDescription Description
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<Byte> GroundSurfaceType
	{
		 get { } //Length: 0
	}

	public IPrimitiveModel<Boolean> IsTouchGround
	{
		 get { } //Length: 0
	}

	public VehicleWheelSlipAngleModel SlipAngle
	{
		 get { } //Length: 0
	}

	public VehicleWheelSlipRatioModel SlipRatio
	{
		 get { } //Length: 0
	}

	public VehicleWheelSpringModel SpringLength
	{
		 get { } //Length: 0
	}

	public CarWheelTickDataModel TickData
	{
		 get { } //Length: 0
	}

	public VehicleWheelDescription get_Description() { }

	public IPrimitiveModel<Byte> get_GroundSurfaceType() { }

	public IPrimitiveModel<Boolean> get_IsTouchGround() { }

	public VehicleWheelSlipAngleModel get_SlipAngle() { }

	public VehicleWheelSlipRatioModel get_SlipRatio() { }

	public VehicleWheelSpringModel get_SpringLength() { }

	public CarWheelTickDataModel get_TickData() { }

}

