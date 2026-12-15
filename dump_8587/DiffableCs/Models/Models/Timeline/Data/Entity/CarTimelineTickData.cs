namespace Models.Timeline.Data.Entity;

public struct CarTimelineTickData
{
	public bool IsWarped; //Field offset: 0x0
	public float SteeringAngle; //Field offset: 0x4
	public CarWheelTimelineTickData FlWheel; //Field offset: 0x8
	public CarWheelTimelineTickData FrWheel; //Field offset: 0x20
	public CarWheelTimelineTickData BlWheel; //Field offset: 0x38
	public CarWheelTimelineTickData BrWheel; //Field offset: 0x50
	public bool EngineActive; //Field offset: 0x68
	public long EngineStateChangeOverTs; //Field offset: 0x70
	public long ParkingOverTs; //Field offset: 0x78
	public bool IsStuckInSurface; //Field offset: 0x80
	public bool IsAvailableToFlip; //Field offset: 0x81
	public bool IsBurnout; //Field offset: 0x82
	public VehicleWaterStateDescription WaterState; //Field offset: 0x88
	public int SleepCounter; //Field offset: 0x90

}

