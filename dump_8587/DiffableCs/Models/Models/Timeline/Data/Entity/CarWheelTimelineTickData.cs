namespace Models.Timeline.Data.Entity;

public struct CarWheelTimelineTickData
{
	public float SpringLength; //Field offset: 0x0
	public bool IsTouchGround; //Field offset: 0x4
	public byte GroundSurfaceType; //Field offset: 0x5
	public float SlipRatio; //Field offset: 0x8
	public int SlipRatioSign; //Field offset: 0xC
	public float SlipAngle; //Field offset: 0x10
	public int SlipAngleSign; //Field offset: 0x14

}

