namespace Models.Models.PhysicsDebug.Data.Helicopter;

public class PhysicsDebugHelicopterTickData
{
	public readonly HelicopterDescription Description; //Field offset: 0x10
	public readonly PhysicsDebugTimeOffsetData TimeOffsetData; //Field offset: 0x18
	public readonly PhysicsDebugDeadReckoningData DeadReckoningData; //Field offset: 0x20
	public readonly PhysicsDebugHelicopterWheelTickData[] Wheels; //Field offset: 0x28
	public readonly PhysicsDebugHelicopterSubTickData[] SubTicks; //Field offset: 0x30

	public PhysicsDebugHelicopterTickData(HelicopterDescription description) { }

	public void Clear() { }

	public PhysicsDebugHelicopterTickData Copy() { }

}

