namespace Models.Models.VehicleEngine;

public class VehicleEngineModel
{
	private readonly IPrimitiveData<Boolean> _engineActive; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _engineStateChangeOverTs; //Field offset: 0x18
	private readonly VehicleEngineSettingsModel _settings; //Field offset: 0x20

	public bool IsActive
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public long StateChangeOverTs
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public VehicleEngineModel(IPrimitiveData<Boolean> engineActive, IPrimitiveData<Int64> engineStateChangeOverTs, VehicleEngineSettingsModel settings) { }

	public float CalculateNormalizedSpeed(long now, bool isActive, long stateChangeOverTs) { }

	public float CalculateNormalizedSpeedByData(long now) { }

	public bool get_IsActive() { }

	public long get_StateChangeOverTs() { }

	public bool IsEnoughSpeedForHandlingByData(long now) { }

	public void set_IsActive(bool value) { }

	public void set_StateChangeOverTs(long value) { }

	public void SwitchState(long now, bool oldIsActive, long oldStateChangeOverTs, out bool newIsActive, out long newStateChangeOverTs) { }

}

