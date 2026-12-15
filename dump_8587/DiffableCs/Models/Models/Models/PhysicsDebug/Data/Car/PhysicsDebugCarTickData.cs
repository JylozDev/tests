namespace Models.Models.PhysicsDebug.Data.Car;

public class PhysicsDebugCarTickData
{
	public readonly CarDescription Description; //Field offset: 0x10
	public readonly PhysicsDebugTimeOffsetData TimeOffsetData; //Field offset: 0x18
	public readonly PhysicsDebugDeadReckoningData DeadReckoningData; //Field offset: 0x20
	public readonly PhysicsDebugCarWheelTickData[] Wheels; //Field offset: 0x28
	public readonly PhysicsDebugCarSubTickData[] SubTicks; //Field offset: 0x30

	public PhysicsDebugCarTickData(CarDescription description) { }

	public void Clear() { }

	public PhysicsDebugCarTickData Copy() { }

}

