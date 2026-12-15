namespace Models.Models.VehicleWater;

public class VehicleWaterModel
{
	private readonly IPrimitiveData<Boolean> _isDrowned; //Field offset: 0x10
	private readonly IPrimitiveData<VehicleWaterStateDescription> _state; //Field offset: 0x18

	public bool IsDrowned
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public VehicleWaterStateDescription State
	{
		 get { } //Length: 181
		 set { } //Length: 73
	}

	public VehicleWaterModel(IPrimitiveData<Boolean> isDrowned, IPrimitiveData<VehicleWaterStateDescription> state) { }

	public void Clear() { }

	public bool get_IsDrowned() { }

	public VehicleWaterStateDescription get_State() { }

	public void set_IsDrowned(bool value) { }

	public void set_State(VehicleWaterStateDescription value) { }

}

