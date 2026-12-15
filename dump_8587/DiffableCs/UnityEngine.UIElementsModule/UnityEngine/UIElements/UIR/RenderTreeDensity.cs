namespace UnityEngine.UIElements.UIR;

internal static class RenderTreeDensity
{

	public static Vector2 Compute(Vector2 worldScale, List<FilterFunction> filters, float panelPixelsPerPoint) { }

	private static int ComputeDownscaleShift(float maxSigma, Vector2 scale, float panelPixelsPerPoint) { }

	private static float ComputeMaxBlurSigma(List<FilterFunction> filters) { }

	public static Vector2 LowerToFit(Vector2 density, Vector2 floor, Vector2 pointSize, Vector2 limit) { }

	private static float QuantizeRatioDown(float ratio) { }

	private static float QuantizeScaleUp(float scale) { }

}

