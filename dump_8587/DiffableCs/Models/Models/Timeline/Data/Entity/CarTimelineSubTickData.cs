namespace Models.Timeline.Data.Entity;

public struct CarTimelineSubTickData
{
	public bool BodyTouchAnyBeforeSubTick; //Field offset: 0x0
	public Vector3 CenterOfMassPosition; //Field offset: 0x4
	public Quaternion CenterOfMassOrientation; //Field offset: 0x10
	public Vector3 LinearVelocity; //Field offset: 0x20
	public Vector3 AngularVelocity; //Field offset: 0x2C

}

