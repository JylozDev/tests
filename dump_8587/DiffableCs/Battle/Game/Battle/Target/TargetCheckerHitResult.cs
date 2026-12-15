namespace Game.Battle.Target;

public struct TargetCheckerHitResult
{
	internal struct InvalidByDistanceResult
	{
		public Vector3 FromPosition; //Field offset: 0x0
		public Vector3 ToPosition; //Field offset: 0xC
		public float MaxDistance; //Field offset: 0x18

	}

	internal struct InvalidByServerRaycastResult
	{
		public Vector3 InteractPosition; //Field offset: 0x0
		public PhysicsBodyId PhysicsBodyId; //Field offset: 0xC
		public Vector3 ContactPosition; //Field offset: 0x14
		public int EntityId; //Field offset: 0x20

	}

	internal struct NotFoundByEntityIdResult
	{
		public int EntityId; //Field offset: 0x0

	}

	private enum ResultType : int
	{
		Valid = 0,
		NotFoundByEntityId = 1,
		InvalidByDistance = 2,
		InvalidByServerRaycast = 3,
	}

	private ResultType _result; //Field offset: 0x0
	private NotFoundByEntityIdResult _notFoundByEntityId; //Field offset: 0x4
	private InvalidByDistanceResult _invalidByDistance; //Field offset: 0x8
	private InvalidByServerRaycastResult _invalidByServerRaycast; //Field offset: 0x24

	public void SetInvalidByDistance(Vector3 fromPosition, Vector3 toPosition, float maxDistance) { }

	public void SetInvalidByServerRaycast(Vector3 interactPosition, PhysicsBodyId physicsBodyId, Vector3 contactPosition, int entityId) { }

	public void SetNotFoundByEntityId(int entityId) { }

	public void SetValid() { }

	public string ToString() { }

	public bool TryGetInvalidByDistance(out InvalidByDistanceResult result) { }

	public bool TryGetInvalidByServerRaycast(out InvalidByServerRaycastResult result) { }

	public bool TryGetNotFoundByEntityId(out NotFoundByEntityIdResult result) { }

}

