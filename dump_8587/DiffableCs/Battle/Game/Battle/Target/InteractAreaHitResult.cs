namespace Game.Battle.Target;

public struct InteractAreaHitResult
{
	internal struct InvalidByAngleResult
	{
		public float Dot; //Field offset: 0x0
		public float RequiredDot; //Field offset: 0x4

	}

	internal struct InvalidByConditionResult
	{
		public InteractAreasConditionType Condition; //Field offset: 0x0

	}

	internal struct InvalidByPriorityResult
	{
		public float Dot; //Field offset: 0x0
		public float HighestDot; //Field offset: 0x4

	}

	private enum ResultType : int
	{
		Valid = 0,
		InvalidByProvider = 1,
		InvalidByCondition = 2,
		InvalidByAngle = 3,
		InvalidByPriority = 4,
		InvalidByInteractArea = 5,
		InvalidByServerRaycast = 6,
		NotFoundByEntityId = 7,
		OutsideArea = 8,
	}

	private ResultType _result; //Field offset: 0x0
	private InvalidByConditionResult _invalidByCondition; //Field offset: 0x4
	private InvalidByAngleResult _invalidByAngle; //Field offset: 0x8
	private InvalidByPriorityResult _invalidByPriority; //Field offset: 0x10
	private InvalidByServerRaycastResult _invalidByServerRaycast; //Field offset: 0x18

	public Color GetColor() { }

	public bool IsInvalidByCondition() { }

	public bool IsOutsideArea() { }

	public bool IsValid() { }

	public void SetInvalidByAngle(float dot, float requiredDot) { }

	public void SetInvalidByCondition(InteractAreasConditionType condition) { }

	public void SetInvalidByInteractArea() { }

	public void SetInvalidByPriority(float dot, float highestDot) { }

	public void SetInvalidByProvider() { }

	public void SetInvalidByServerRaycast(Vector3 interactPosition, PhysicsBodyId physicsBodyId, Vector3 contactPosition, int entityId) { }

	public void SetNotFoundByEntityId() { }

	public void SetOutsideArea() { }

	public void SetValid() { }

	public string ToString() { }

	public bool TryGetInvalidByAngle(out InvalidByAngleResult result) { }

	public bool TryGetInvalidByCondition(out InvalidByConditionResult result) { }

	public bool TryGetInvalidByPriority(out InvalidByPriorityResult result) { }

	public bool TryGetInvalidByServerRaycast(out InvalidByServerRaycastResult result) { }

}

