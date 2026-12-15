namespace Models.Physics.Shapes.Hull.Assertion;

public static class HullAssertionExtension
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public HullShapeData hull; //Field offset: 0x10

		public <>c__DisplayClass0_0() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__0() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__1() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__10() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__11() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__12() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__13() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__14() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__15() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__16() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__17() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__18() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__19() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__2() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__3() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__4() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__5() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__6() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__7() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__8() { }

		internal IEither<String, Unit> <ValidateQuickHull>b__9() { }

	}


	private static bool ArrayCapacityValidation(in NativeArray<T>& array, int capacity) { }

	private static bool FloatValidation(float value) { }

	private static IEither<String, Unit> HullBoundingBoxValidation(in HullShapeData hull) { }

	private static IEither<String, Unit> HullCapacitiesValidation(in HullShapeData hull) { }

	private static IEither<String, Unit> HullConvexEdgesValidation(in HullShapeData hull, float convexEdgeDotEps) { }

	private static IEither<String, Unit> HullConvexFacesValidation(in HullShapeData hull, float faceConvexityDotEps) { }

	private static IEither<String, Unit> HullCoplanarFacesValidation(in HullShapeData hull, float vertexOnPlaneDistanceEps) { }

	private static IEither<String, Unit> HullCountsValidation(in HullShapeData hull) { }

	private static IEither<String, Unit> HullEdgesIsCrossProductOfAdjFaceNormalsValidation(in HullShapeData hull, float sameNormalDot) { }

	private static IEither<String, Unit> HullEdgesTwinsPatternValidation(in HullShapeData hull) { }

	private static IEither<String, Unit> HullFaceLoopsValidation(in HullShapeData hull) { }

	private static IEither<String, Unit> HullFaceMaxVertexCountValidation(in HullShapeData hull) { }

	private static IEither<String, Unit> HullFreeVerticesValidation(in HullShapeData hull) { }

	private static IEither<String, Unit> HullNormalsValidation(in HullShapeData hull, float planeNormalLengthEps) { }

	private static IEither<String, Unit> HullNumericalValidation(in HullShapeData hull) { }

	private static IEither<String, Unit> HullPointersValidation(in HullShapeData hull) { }

	private static IEither<String, Unit> HullSameVertexValidation(in HullShapeData hull, float sameVertexDistanceSqrEps) { }

	private static IEither<String, Unit> HullSingleEdgeBetweenFacesValidation(in HullShapeData hull) { }

	private static IEither<String, Unit> HullVerticesLineCombination(in HullShapeData hull, float vertexOnLineDistanceSqrEps) { }

	private static IEither<String, Unit> HullVerticesNormalValidation(in HullShapeData hull, float sameNormalDot) { }

	private static IEither<String, Unit> HullVerticesOnFacePlanesValidation(in HullShapeData hull, float vertexOnPlaneDistanceEps) { }

	private static IEither<String, Unit> HullVolumeValidation(in HullShapeData hull, float vertexOnPlaneDistanceEps) { }

	private static bool IntRangeValidation(int value, int min, int max) { }

	public static IEither<String, Unit> ValidateQuickHull(HullShapeData hull) { }

	private static bool VectorNumericalValidation(in float3 vector) { }

}

