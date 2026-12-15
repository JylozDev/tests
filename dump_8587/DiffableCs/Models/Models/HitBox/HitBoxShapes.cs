namespace Models.HitBox;

public static class HitBoxShapes
{

	public static int AddBoxShape(HitBoxShapesData data, in Vector3 position, in Quaternion orientation, float width, float height, float length) { }

	public static int AddCapsuleShape(HitBoxShapesData data, in Vector3 position, in Vector3 up, float radius, float length) { }

	public static int AddHullData(HitBoxShapesData data, in HullShapeData hullData) { }

	public static int AddHullShape(HitBoxShapesData data, in Vector3 position, in Quaternion orientation, int hullDataId) { }

	public static int AddSphereShape(HitBoxShapesData data, in Vector3 position, float radius) { }

	public static void Clear(HitBoxShapesData data) { }

	private static void SetBoxShape(ref HitBoxBoxShape shape, in Vector3 position, in Quaternion orientation, float width, float height, float length) { }

	private static void SetCapsuleShape(ref HitBoxCapsuleShape shape, in Vector3 position, in Vector3 up, float radius, float length) { }

	private static void SetHullShape(ref HitBoxHullShape shape, in Vector3 position, in Quaternion orientation, int hullDataId, PhysicsLinkedListData<HullShapeData> hullData) { }

	private static void SetSphereShape(ref HitBoxSphereShape shape, in Vector3 position, float radius) { }

}

