namespace Models.Physics.Shapes;

public static class PhysicsShapes
{
	public const int LocalTransformNullId = -1; //Field offset: 0x0

	public static int AddBoxShape(PhysicsShapesData data, float width, float height, float length, in Vector3 localPosition, in Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction) { }

	public static int AddBoxShape(PhysicsShapesData data, float width, float height, float length, byte surfaceType, int hitType, float restitution, float friction) { }

	private static int AddBoxShape(PhysicsShapesData data, float width, float height, float length, int localTransformId, byte surfaceType, int hitType, float restitution, float friction) { }

	private static int AddCapsuleShape(PhysicsShapesData data, float length, float radius, int localTransformId, byte surfaceType, int hitType, float restitution, float friction) { }

	public static int AddCapsuleShape(PhysicsShapesData data, float length, float radius, byte surfaceType, int hitType, float restitution, float friction) { }

	public static int AddCapsuleShape(PhysicsShapesData data, float length, float radius, in Vector3 localPosition, in Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction) { }

	public static int AddCompound(PhysicsShapesData data, CompoundShape compoundShape) { }

	private static int AddEmptyShapeToList(PhysicsShapeLinkedListData<T> data) { }

	public static int AddHullData(PhysicsShapesData data, in HullShapeData hullData) { }

	private static int AddHullShape(PhysicsShapesData data, int hullDataId, int localTransformId, byte surfaceType, int hitType, float restitution, float friction) { }

	public static int AddHullShape(PhysicsShapesData data, int hullDataId, in Vector3 localPosition, in Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction) { }

	public static int AddHullShape(PhysicsShapesData data, int hullDataId, byte surfaceType, int hitType, float restitution, float friction) { }

	private static int AddLocalTransform(PhysicsShapesData data, in Vector3 position, in Quaternion orientation) { }

	private static int AddPlayerShape(PhysicsShapesData data, float length, float radius, int localTransformId, byte surfaceType, int hitType, float restitution, float friction) { }

	public static int AddPlayerShape(PhysicsShapesData data, float length, float radius, byte surfaceType, int hitType, float restitution, float friction) { }

	public static int AddPlayerShape(PhysicsShapesData data, float length, float radius, in Vector3 localPosition, byte surfaceType, int hitType, float restitution, float friction) { }

	public static int AddRoundedBoxShape(PhysicsShapesData data, float width, float height, float length, float roundRadius, byte surfaceType, int hitType, float restitution, float friction) { }

	private static int AddRoundedBoxShape(PhysicsShapesData data, float width, float height, float length, float roundRadius, int localTransformId, byte surfaceType, int hitType, float restitution, float friction) { }

	public static int AddRoundedBoxShape(PhysicsShapesData data, float width, float height, float length, float roundRadius, in Vector3 localPosition, in Quaternion localOrientation, byte surfaceType, int hitType, float restitution, float friction) { }

	private static int AddSphereShape(PhysicsShapesData data, float radius, int localTransformId, byte surfaceType, int hitType, float restitution, float friction) { }

	public static int AddSphereShape(PhysicsShapesData data, float radius, byte surfaceType, int hitType, float restitution, float friction) { }

	public static int AddSphereShape(PhysicsShapesData data, float radius, in Vector3 localPosition, byte surfaceType, int hitType, float restitution, float friction) { }

	public static int AddTerrain(PhysicsShapesData data, float sizeX, float sizeZ, int verticesCountX, int verticesCountZ, float thickness, float restitution, float friction, Single[] heightData, Single[] spatialTreeData, Byte[] surfaceTypeData, Byte[] runtimeSurfaceTypeData, Single[] edgeAnglesData) { }

	public static int AddTriangleShape(PhysicsShapesData data, in Vector3 worldPositionA, in Vector3 worldPositionB, in Vector3 worldPositionC, byte surfaceType, int hitType, float restitution, float friction) { }

	public static PhysicsShapesData BuildData(int playerCapacity, int sphereCapacity, int boxCapacity, int roundedBoxCapacity, int triangleCapacity, int capsuleCapacity, int hullCapacity, int hullDataCapacity, int terrainCapacity, int compoundCapacity, int localTransformCapacity, int compoundItemCapacity) { }

	private static PhysicsShapeLinkedListData<T> BuildShapeLinkedListData(int capacity) { }

	public static void ChangeBoxShape(ref BoxShapeData boxShape, float width, float height, float length) { }

	public static void ChangeCapsuleShape(ref CapsuleShapeData capsuleShape, float length, float radius) { }

	public static void ChangePlayerShape(ref PlayerShapeData playerShape, float length, float radius) { }

	public static void ChangeRoundedBoxShape(ref RoundedBoxShapeData roundedBoxShape, float width, float height, float length, float roundRadius) { }

	public static void ChangeSphereShape(ref SphereShapeData sphereShape, float radius) { }

	public static void ChangeTriangleShape(ref TriangleShapeData triangleShape, in Vector3 worldPositionA, in Vector3 worldPositionB, in Vector3 worldPositionC) { }

	public static void Clear(PhysicsShapesData data) { }

	private static void GetBoxShapeAABB(in BoxShapeData data, in Vector3 position, in Quaternion orientation, out AABB aabb) { }

	private static OBB GetBoxShapeOBB(in BoxShapeData data, in Vector3 position, in Quaternion orientation) { }

	private static float GetBoxShapeVolume(in BoxShapeData data) { }

	private static void GetCapsuleShapeAABB(in CapsuleShapeData data, in Vector3 position, in Quaternion orientation, out AABB aabb) { }

	private static OBB GetCapsuleShapeOBB(in CapsuleShapeData data, in Vector3 position, in Quaternion orientation) { }

	private static void GetCompoundAABB(in CompoundShapeData data, in Vector3 position, in Quaternion orientation, out AABB aabb) { }

	private static OBB GetCompoundOBB(in CompoundShapeData data, in Vector3 position, in Quaternion orientation) { }

	private static float GetCompoundShapeVolume(in CompoundShapeData data) { }

	private static void GetHullShapeAABB(in RuntimeHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData, in Vector3 position, in Quaternion orientation, out AABB aabb) { }

	private static OBB GetHullShapeOBB(in RuntimeHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData, in Vector3 position, in Quaternion orientation) { }

	private static float GetHullShapeVolume(in RuntimeHullShapeData data, PhysicsLinkedListData<HullShapeData> hullData) { }

	private static void GetPlayerShapeAABB(in PlayerShapeData data, in Vector3 position, out AABB aabb) { }

	private static OBB GetPlayerShapeOBB(in PlayerShapeData data, in Vector3 position) { }

	private static void GetRoundedBoxShapeAABB(in RoundedBoxShapeData data, in Vector3 position, in Quaternion orientation, out AABB aabb) { }

	private static OBB GetRoundedBoxShapeOBB(in RoundedBoxShapeData data, in Vector3 position, in Quaternion orientation) { }

	private static float GetRoundedBoxShapeVolume(in RoundedBoxShapeData data) { }

	public static void GetShapeLocalTransform(PhysicsShapesData data, ShapeType type, int id, out Vector3 shapeLocalPosition, out Quaternion shapeLocalOrientation) { }

	private static void GetShapeLocalTransform(PhysicsShapeLinkedListData<T> data, PhysicsLinkedListData<PhysicsShapeLocalTransformData> localTransforms, int id, out Vector3 shapePosition, out Quaternion shapeOrientation) { }

	public static OBB GetShapeOBB(PhysicsShapesData data, ShapeType type, int id, in Vector3 bodyPosition, in Quaternion bodyOrientation) { }

	private static void GetShapeTransform(PhysicsShapeLinkedListData<T> data, PhysicsLinkedListData<PhysicsShapeLocalTransformData> localTransforms, int id, in Vector3 bodyPosition, in Quaternion bodyOrientation, out Vector3 shapePosition, out Quaternion shapeOrientation) { }

	public static void GetShapeTransform(PhysicsShapesData data, ShapeType type, int id, in Vector3 bodyPosition, in Quaternion bodyOrientation, out Vector3 shapePosition, out Quaternion shapeOrientation) { }

	public static void GetShapeTransformAndAABB(PhysicsShapesData data, ShapeType type, int id, in Vector3 bodyPosition, in Quaternion bodyOrientation, out Vector3 shapePosition, out Quaternion shapeOrientation, out AABB aabb) { }

	private static void GetSphereShapeAABB(in SphereShapeData data, in Vector3 position, out AABB aabb) { }

	private static OBB GetSphereShapeOBB(in SphereShapeData data, in Vector3 position) { }

	private static void GetTerrainAABB(in TerrainShapeData data, in Vector3 position, out AABB aabb) { }

	private static OBB GetTerrainOBB(in TerrainShapeData data, in Vector3 position) { }

	private static void GetTriangleShapeAABB(in TriangleShapeData data, out AABB aabb) { }

	private static OBB GetTriangleShapeOBB(in TriangleShapeData data) { }

	public static float GetVolume(PhysicsShapesData data, ShapeType type, int id) { }

	private static void RecalculateCompoundLocalBoundingBox(PhysicsShapesData data, ref CompoundShapeData compound) { }

	private static void RecalculateTerrainAABBOffsets(ref TerrainShapeData data) { }

	private static void RemoveCompoundShape(PhysicsShapesData data, int id) { }

	public static void RemoveHullData(PhysicsShapesData data, int hullDataId) { }

	private static void RemoveLocalTransform(PhysicsLinkedListData<PhysicsShapeLocalTransformData> localTransforms, int id) { }

	private static void RemoveShape(PhysicsShapeLinkedListData<T> list, PhysicsLinkedListData<PhysicsShapeLocalTransformData> localTransforms, int id) { }

	private static void RemoveShape(PhysicsLinkedListData<T> list, int id) { }

	public static void RemoveShape(PhysicsShapesData data, ShapeType type, int id) { }

}

