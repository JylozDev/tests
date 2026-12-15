namespace Models.Models.PhysicsDebug.Data.BattleCharacter;

public class PhysicsDebugBattleCharacterSubTickData
{
	public Vector3 PositionCoM; //Field offset: 0x10
	public Quaternion OrientationCoM; //Field offset: 0x1C
	public Vector3 LinearVelocity; //Field offset: 0x2C
	public int ManifoldsCount; //Field offset: 0x38
	public ManifoldPoint[] Manifolds; //Field offset: 0x40

	public PhysicsDebugBattleCharacterSubTickData() { }

	public void Clear() { }

	public void CopyTo(PhysicsDebugBattleCharacterSubTickData copy) { }

}

