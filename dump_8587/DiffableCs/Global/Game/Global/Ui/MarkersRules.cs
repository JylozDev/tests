namespace Game.Global.UI;

public static class MarkersRules
{
	public static readonly Vector2 CenterNormalizedPoint; //Field offset: 0x0
	private const float HalfViewport = 0,5; //Field offset: 0x0
	private const float CircleRadius = 0,18; //Field offset: 0x0
	private const float CircleRadiusSqr = 0,0324; //Field offset: 0x0
	private const float EllipseRadiusCoefX = 0,75; //Field offset: 0x0
	private const float EllipseRadiusCoefY = 0,75; //Field offset: 0x0
	private const float EllipseRadiusY = 0,375; //Field offset: 0x0
	private const float EllipseRadiusX = 0,375; //Field offset: 0x0
	private const float AngleOffset = 180; //Field offset: 0x0
	private const float BorderOffset = 100; //Field offset: 0x0

	private static MarkersRules() { }

	public static Vector2 ClampViewportByRectangle(Vector2 viewportPosition, Vector2 leftDown, Vector2 rightUp, out bool inRectangle) { }

	public static Vector2 ConvertNormalizedPosition(Vector2 normalizedPosition, Rect fromRect, Rect toRect) { }

	public static float GetAngle(Vector2 originViewportPosition, Vector3 targetViewportPosition, float baseAngle) { }

	public static void GetBoundsByRatio(Vector2 ratio, out Vector2 boundMin, out Vector2 boundMax) { }

	public static Vector2 GetCircleBorderPosition(RectTransform rectTransform, Vector2 parentNormalizedPosition, bool isTargetBehindCamera, out bool insideCircle, out float angle, bool alwaysOnCircle = false) { }

	public static Vector2 GetCircleBorderPositionByWorldDirection(RectTransform rectTransform, Vector3 cameraWorldForward, Vector3 targetWorldDirection, Vector2 parentNormalizedPosition, bool isTargetBehindCamera, out bool insideCircle, out float angle, bool alwaysOnCircle = false) { }

	public static Vector2 GetEllipseBorderPosition(Vector2 parentNormalizedPosition, bool isTargetBehindCamera, out bool insideEllipse, out float angle, bool alwaysOnEllipse = false) { }

	public static Vector2 GetEllipseBorderPositionByWorldDirection(Vector3 cameraWorldForward, Vector3 targetWorldDirection, Vector2 parentNormalizedPosition, bool isTargetBehindCamera, out bool insideEllipse, out float angle, bool alwaysOnEllipse = false) { }

	public static Vector2 GetOffsetRatio(RectTransform canvas) { }

	private static Vector2 GetViewPortNormalizedByBounds(Vector3 viewPortNormalizedPosition, Vector2 boundsMin, Vector2 boundsMax, out bool inScreen) { }

	public static Vector2 GetViewportPositionByBounds(Camera camera, Vector3 viewWorldPosition, Vector2 boundsMin, Vector2 boundsMax, out bool inScreen) { }

}

