namespace Game.Battle.Target;

public struct TargetHitResult
{
	internal struct InvalidByPriorityResult
	{
		public int WasTargetPriority; //Field offset: 0x0
		public int FoundTargetPriority; //Field offset: 0x4

	}

	internal struct InvalidByRaycastTargetOptionsResult
	{
		public RaycastTargetOptions RaycastTargetOptions; //Field offset: 0x0

	}

	private enum ResultType : int
	{
		Valid = 0,
		IsObstacle = 1,
		InvalidByObstacle = 2,
		InvalidByRaycastTargetOptions = 3,
		InvalidByPriority = 4,
		InvalidByChecker = 5,
	}

	private ResultType _result; //Field offset: 0x0
	private TargetCheckerHitResult _targetCheckerHitResult; //Field offset: 0x4
	private InvalidByRaycastTargetOptionsResult _invalidByRaycastTargetOptions; //Field offset: 0x4C
	private InvalidByPriorityResult _invalidByPriority; //Field offset: 0x60

	public Color GetColor() { }

	public bool IsObstacle() { }

	public bool IsValid() { }

	public void SetInvalidByChecker(TargetCheckerHitResult targetCheckerHitResult) { }

	public void SetInvalidByObstacle() { }

	public void SetInvalidByPriority(int wasTargetPriority, int foundTargetPriority) { }

	public void SetInvalidByRaycastTargetOptions(RaycastTargetOptions raycastTargetOptions) { }

	public void SetIsObstacle() { }

	public void SetValid() { }

	public string ToString() { }

	public bool TryGetInvalidByChecker(out TargetCheckerHitResult result) { }

	public bool TryGetInvalidByPriority(out InvalidByPriorityResult result) { }

	public bool TryGetInvalidByRaycastTargetOptions(out InvalidByRaycastTargetOptionsResult result) { }

}

