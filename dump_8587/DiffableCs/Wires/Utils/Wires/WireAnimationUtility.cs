namespace Utils.Wires;

public static class WireAnimationUtility
{
	private static readonly int _windStrengthCurveID; //Field offset: 0x0
	private static readonly int _tanHalfFovY; //Field offset: 0x4

	private static WireAnimationUtility() { }

	public static void AnimateMaterialInstance(Material materialInstance, float windStrengthCurve) { }

	public static void AnimateMaterialPropertyBlock(MaterialPropertyBlock materialPropertyBlock, float windStrengthCurve) { }

	public static float GetWireWindStrengthCurve(WireAnimationSettings settings) { }

	public static void SetGlobalAntiAliasingProperty(Camera camera) { }

}

