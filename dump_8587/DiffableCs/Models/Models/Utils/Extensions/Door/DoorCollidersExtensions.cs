namespace Models.Utils.Extensions.Door;

public static class DoorCollidersExtensions
{

	public static OBB CalculateOBBForState(IReadOnlyList<SwingDoorPartDescription> swingParts, IReadOnlyList<SlideDoorPartDescription> slideParts, DoorStateDescription doorStateDescription) { }

	private static ValueTuple<Boolean, AABB> UpdateAABBByDoorPartBreakableColliders(bool aabbInitialized, AABB aabb, IReadOnlyList<DoorBreakableColliderDescription> breakableColliders, Span<Single> doorPartTransformMatrix, in Quaternion doorPartOrientation) { }

	private static ValueTuple<Boolean, AABB> UpdateAABBByDoorPartColliders(bool aabbInitialized, AABB aabb, IReadOnlyList<DoorColliderDescription> colliders, Span<Single> doorPartTransformMatrix, in Quaternion doorPartOrientation) { }

}

