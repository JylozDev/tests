namespace Models.Timeline.Data.Entity;

public struct HelicopterTimelineData
{
	public bool BodyTouchAnyBeforeSubTick; //Field offset: 0x0
	public Vector3 CenterOfMassPosition; //Field offset: 0x4
	public Quaternion CenterOfMassOrientation; //Field offset: 0x10
	public Vector3 LinearVelocity; //Field offset: 0x20
	public Vector3 AngularVelocity; //Field offset: 0x2C
	public float FLSpringLength; //Field offset: 0x38
	public float FRSpringLength; //Field offset: 0x3C
	public float BLSpringLength; //Field offset: 0x40
	public float BRSpringLength; //Field offset: 0x44
	public bool EngineActive; //Field offset: 0x48
	public long EngineStateChangeOverTs; //Field offset: 0x50
	public float ThrustInput; //Field offset: 0x58
	public VehicleWaterStateDescription WaterState; //Field offset: 0x60
	public int SleepCounter; //Field offset: 0x68

}

