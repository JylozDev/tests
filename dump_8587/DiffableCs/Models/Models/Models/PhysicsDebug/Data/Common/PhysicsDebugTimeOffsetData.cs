namespace Models.Models.PhysicsDebug.Data.Common;

public class PhysicsDebugTimeOffsetData
{
	public float TimeOffsetNormalized; //Field offset: 0x10
	public float TimeOffsetTargetNormalized; //Field offset: 0x14
	public long DrawTs; //Field offset: 0x18
	public long TargetDrawTs; //Field offset: 0x20
	public long SimulatedDrawTs; //Field offset: 0x28
	public long PlayerDrawTs; //Field offset: 0x30

	public PhysicsDebugTimeOffsetData() { }

	public void Clear() { }

	public void CopyTo(PhysicsDebugTimeOffsetData copy) { }

}

