namespace Models.HitBox;

public static class HitBoxes
{
	private const int _vectorDataSize = 3; //Field offset: 0x0
	private static readonly Single[] _unitYData; //Field offset: 0x0
	private const int _shapesStartCapacity = 8; //Field offset: 0x0
	private static readonly Single[] _vectorResult; //Field offset: 0x8
	private static Int32[] _sphereShapeIds; //Field offset: 0x10
	private static Int32[] _capsuleShapeIds; //Field offset: 0x18
	private static Int32[] _boxShapeIds; //Field offset: 0x20
	private static Int32[] _hullShapeIds; //Field offset: 0x28

	private static HitBoxes() { }

	public static int AddHitBox(HitBoxesData data, PhysicsBodyId bodyId, int previousHitBoxId, int partsStartPointer, int partsCount, float minX, float minY, float minZ, float maxX, float maxY, float maxZ) { }

	private static int AddHitBoxData(HitBoxesData data, PhysicsBodyId bodyId, int previousHitBoxId, int hitBoxesPartsStartPointer, int spheresCount, int capsulesCount, int boxesCount, int hullsCount) { }

	public static void AddHitBoxPart(HitBoxesData data, int hitType, byte surfaceType, HitBoxShapeType shapeType, int shapeId) { }

	public static int AddSkeletonHitBox(HitBoxesData data, PhysicsBodyId bodyId, int previousHitBoxId, int skeletonIndex, SkeletonHitBoxConfig hitBoxDescription, Span<Single> hitBoxesBonesData, int boneHitBoxesBonesDataSize, int skeletonHitBoxesBonesDataSize) { }

	public static int AddTransformHitBox(HitBoxesData data, PhysicsBodyId bodyId, int previousHitBoxId, TransformHitBoxDescription hitBoxDescription, in Vector3 worldPosition, in Quaternion worldOrientation) { }

	public static void Clear(HitBoxesData data) { }

	private static void UpdateShapeIdsCapacity(int spheresCount, int capsulesCount, int boxesCount, int hullsCount) { }

}

