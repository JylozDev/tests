namespace Models.Utils.Extensions;

public static class MeleeAttackExtensions
{
	private struct MeleeAttackHit
	{
		public PhysicsBodyId ContactBodyId; //Field offset: 0x0
		public int ContactHitBoxId; //Field offset: 0x8
		public bool ContactOverlap; //Field offset: 0xC
		public Vector3 ContactPosition; //Field offset: 0x10
		public Vector3 ContactNormal; //Field offset: 0x1C
		public float ContactDistance; //Field offset: 0x28

		public virtual string ToString() { }

	}

	private static readonly HitBoxSphereCastResult _hitBoxSphereCastResult; //Field offset: 0x0
	private static readonly SphereCastResult _sphereCastResult; //Field offset: 0x8
	private static MeleeAttackHit[] _meleeAttackHits; //Field offset: 0x10

	private static MeleeAttackExtensions() { }

	public static Vector3 CalculateTarget(SphereCastModel sphereCastModel, PhysicsData data, HitBoxesData hitBoxesData, in Vector3 sourceBodyPosition, in Vector3 castFrom, in Vector3 castDirection, float castLength, float castRadius, float minTargetYawCos, PhysicsBodyId ignoreBodyId) { }

	private static Vector3 CalculateTargetPosition(PhysicsData data, HitBoxesData hitBoxesData, in MeleeAttackHit targetHit, in Vector3 castFrom, in Vector3 castDirection, float castLength) { }

	private static float CalculateTargetYawCos(PhysicsData data, in Vector3 sourcePosition, in Vector3 sourceDirection, PhysicsBodyId targetBodyId) { }

	private static Span<MeleeAttackHit> CollectMeleeHits(HitBoxSphereCastResult hitBoxSphereCastResult, SphereCastResult sphereCastResult) { }

	public static bool IsMeleeTarget(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId) { }

	private static bool TryGetTargetHit(PhysicsData data, in Vector3 sourceBodyPosition, in Vector3 sourceCastDirection, float minTargetYawCos, Span<MeleeAttackHit> hits, out MeleeAttackHit targetHit) { }

}

