namespace Game.Battle.PhysicsDebug.View.Common;

public class PhysicsDebugTimeOffsetView : MonoBehaviour
{
	public float TimeOffsetNormalized; //Field offset: 0x20
	public float TimeOffsetTargetNormalized; //Field offset: 0x24
	[Space]
	public long DrawTs; //Field offset: 0x28
	public long TargetDrawTs; //Field offset: 0x30
	[Space]
	public long SimulatedDrawTs; //Field offset: 0x38
	public long PlayerDrawTs; //Field offset: 0x40

	public PhysicsDebugTimeOffsetView() { }

}

