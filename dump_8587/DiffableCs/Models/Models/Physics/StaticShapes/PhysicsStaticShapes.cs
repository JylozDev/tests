namespace Models.Physics.StaticShapes;

public static class PhysicsStaticShapes
{

	public static int AddBox(PhysicsStaticShapesData data, float width, float height, float length, in Vector3 worldPosition, in Quaternion worldOrientation, byte surfaceType, int hitType, float restitution, float friction) { }

	public static int AddCapsule(PhysicsStaticShapesData data, float length, float radius, in Vector3 worldPosition, in Quaternion worldOrientation, byte surfaceType, int hitType, float restitution, float friction) { }

	public static int AddHull(PhysicsStaticShapesData data, int hullDataId, in Vector3 worldPosition, in Quaternion worldOrientation, byte surfaceType, int hitType, float restitution, float friction) { }

	public static int AddHullData(PhysicsStaticShapesData data, in HullShapeData hullData) { }

	public static int AddTriangle(PhysicsStaticShapesData data, in Vector3 worldPositionA, in Vector3 worldPositionB, in Vector3 worldPositionC, byte surfaceType, int hitType, float restitution, float friction) { }

	public static PhysicsStaticShapesData BuildData(int boxCapacity, int triangleCapacity, int capsuleCapacity, int hullCapacity, int hullDataCapacity) { }

	private static void CalculateBoxTransformMatrix(in StaticBoxShapeData data, Span<Single> transformMatrixResult) { }

	private static void CalculateCapsuleTransformMatrix(in StaticCapsuleShapeData data, Span<Single> transformMatrixResult) { }

	private static void CalculateHullTransformMatrix(in StaticHullShapeData data, Span<Single> transformMatrixResult) { }

	public static void CalculateTransformMatrix(PhysicsStaticShapesData data, StaticShapeType type, int id, Span<Single> transformMatrixResult) { }

	private static void CalculateTriangleTransformMatrix(in StaticTriangleShapeData data, Span<Single> transformMatrixResult) { }

	public static void Clear(PhysicsStaticShapesData data) { }

	public static AABB GetAABB(PhysicsStaticShapesData data, StaticShapeType type, int id) { }

	private static AABB GetBoxAABB(in StaticBoxShapeData data) { }

	private static OBB GetBoxOBB(in StaticBoxShapeData data) { }

	private static void GetBoxTransform(in StaticBoxShapeData data, out Vector3 shapePosition, out Quaternion shapeOrientation) { }

	private static AABB GetCapsuleAABB(in StaticCapsuleShapeData data) { }

	private static OBB GetCapsuleOBB(in StaticCapsuleShapeData data) { }

	private static void GetCapsuleTransform(in StaticCapsuleShapeData data, out Vector3 shapePosition, out Quaternion shapeOrientation) { }

	private static AABB GetHullAABB(in StaticHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData) { }

	private static OBB GetHullOBB(in StaticHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData) { }

	private static void GetHullTransform(in StaticHullShapeData data, out Vector3 shapePosition, out Quaternion shapeOrientation) { }

	public static OBB GetOBB(PhysicsStaticShapesData data, StaticShapeType type, int id) { }

	public static void GetShapeTransform(PhysicsStaticShapesData data, StaticShapeType type, int id, out Vector3 shapePosition, out Quaternion shapeOrientation) { }

	private static AABB GetTriangleAABB(in StaticTriangleShapeData data) { }

	private static OBB GetTriangleOBB(in StaticTriangleShapeData data) { }

	private static void GetTriangleTransform(in StaticTriangleShapeData data, out Vector3 shapePosition, out Quaternion shapeOrientation) { }

	public static void RemoveHullData(PhysicsStaticShapesData data, int hullDataId) { }

	private static void RemoveShape(PhysicsLinkedListData<T> list, int id) { }

	public static void RemoveShapeUnsafe(PhysicsStaticShapesData data, StaticShapeType type, int id) { }

}

