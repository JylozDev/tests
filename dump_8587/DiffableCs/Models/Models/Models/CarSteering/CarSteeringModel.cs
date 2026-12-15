namespace Models.Models.CarSteering;

public class CarSteeringModel
{
	private readonly IPrimitiveData<Single> _angle; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _forceSteeringToLeft; //Field offset: 0x18
	private readonly IPrimitiveData<Int64> _forceSteeringEndTs; //Field offset: 0x20

	public float Angle
	{
		 get { } //Length: 70
		 set { } //Length: 89
	}

	public long ForceSteeringEndTs
	{
		 get { } //Length: 70
	}

	public bool IsForceSteering
	{
		 get { } //Length: 127
	}

	public bool IsForceSteeringToLeft
	{
		 get { } //Length: 90
	}

	public bool IsForceSteeringToRight
	{
		 get { } //Length: 93
	}

	public CarSteeringModel(CarSteeringData data) { }

	public void ClearForceSteering() { }

	public float get_Angle() { }

	public long get_ForceSteeringEndTs() { }

	public bool get_IsForceSteering() { }

	public bool get_IsForceSteeringToLeft() { }

	public bool get_IsForceSteeringToRight() { }

	public void set_Angle(float value) { }

	public void SetForceSteering(long endTs, bool isLeft) { }

	private void SetForceSteeringEndTs(long value) { }

	private void SetForceSteeringToLeft(bool value) { }

}

