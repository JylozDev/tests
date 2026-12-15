namespace Game.Battle.TargetHint;

public static class TargetHintRules
{

	private static float GetNearestIgnoreDistance(int raycastNum, RaycastHit[] raycastHits, HashSet<Collider> ignoreColliders) { }

	private static float GetSolidObjectDistance(HashSet<Collider> ignoreColliders, HashSet<Collider> targetHintBlockingGlasses, RaycastHit raycastHit, float solidObjectDistance, float nearestIgnoreDistance) { }

	public static bool IsBlockedBySolidObject(int raycastNum, RaycastHit[] raycastHits, float distanceToHint, HashSet<Collider> ignoreColliders, HashSet<Collider> targetHintBlockingGlasses) { }

}

