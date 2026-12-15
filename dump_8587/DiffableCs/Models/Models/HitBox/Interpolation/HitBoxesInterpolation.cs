namespace Models.HitBox.Interpolation;

public static class HitBoxesInterpolation
{

	private static void CopyHitBox(HitBoxesData currentHitBoxesData, HitBoxesData interpolatedHitBoxesData, in HitBoxData currentHitBoxData) { }

	private static void CopyHitBoxParts(HitBoxesData currentHitBoxesData, HitBoxesData interpolatedHitBoxesData, in HitBoxData currentHitBoxData) { }

	private static int CopyHullShape(HitBoxShapesData currentShapes, int currentShapeId, HitBoxShapesData interpolatedShapes) { }

	private static int CopyShape(HitBoxShapesData currentShapes, int currentShapeId, HitBoxShapesData interpolatedShapes, HitBoxShapeType shapeType) { }

	public static void Interpolate(HitBoxesData previousHitBoxesData, HitBoxesData currentHitBoxesData, HitBoxesData interpolatedHitBoxesData, float dt) { }

	private static int InterpolateBoxShape(HitBoxShapesData interpolatedShapes, ref HitBoxBoxShape shape1, ref HitBoxBoxShape shape2, float dt) { }

	private static int InterpolateCapsuleShape(HitBoxShapesData interpolatedShapes, ref HitBoxCapsuleShape shape1, ref HitBoxCapsuleShape shape2, float dt) { }

	private static void InterpolateHitBox(HitBoxesData previousHitBoxesData, int previousHitBoxId, HitBoxesData currentHitBoxesData, HitBoxesData interpolatedHitBoxesData, in HitBoxData currentHitBoxData, float dt) { }

	private static void InterpolateHitBoxParts(HitBoxesData previousHitBoxesData, int previousHitBoxId, HitBoxesData currentHitBoxesData, HitBoxesData interpolatedHitBoxesData, in HitBoxData currentHitBoxData, float dt) { }

	private static int InterpolateHullShape(HitBoxShapesData interpolatedShapes, ref HitBoxHullShape shape1, ref HitBoxHullShape shape2, PhysicsLinkedListData<HullShapeData> hullData, float dt) { }

	private static int InterpolateShape(HitBoxShapesData previousShapes, int previousShapeId, HitBoxShapesData currentShapes, int currentShapeId, HitBoxShapesData interpolatedShapes, float dt, HitBoxShapeType shapeType) { }

	private static int InterpolateSphereShape(HitBoxShapesData interpolatedShapes, ref HitBoxSphereShape shape1, ref HitBoxSphereShape shape2, float dt) { }

}

