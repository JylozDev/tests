namespace Tripolygon.UModelerX.Runtime;

public abstract class IHandles
{
	[CompilerGenerated]
	private static Vector2 <ScreenScaledFactor>k__BackingField; //Field offset: 0x0

	public abstract Color HandleColor
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public static Vector2 ScreenScaledFactor
	{
		[CompilerGenerated]
		 get { } //Length: 92
		[CompilerGenerated]
		 set { } //Length: 101
	}

	public abstract Color SelectedColor
	{
		 get { } //Length: 0
	}

	public abstract Color XAxisColor
	{
		 get { } //Length: 0
	}

	public abstract Color YAxisColor
	{
		 get { } //Length: 0
	}

	public abstract Color ZAxisColor
	{
		 get { } //Length: 0
	}

	private static IHandles() { }

	protected IHandles() { }

	public abstract void BeginGUI() { }

	public abstract void ConeHandleCap(Vector3 position, Quaternion rotation, float size, EventType eventType) { }

	public abstract void CubeHandleCap(Vector3 position, Quaternion rotation, float size, EventType eventType) { }

	public abstract void DrawAALine(Vector3 p0, Vector3 p1, float thickness) { }

	public abstract void DrawArrow(Vector3 p0, Vector3 p1, float capSizeMin = 0,2, float capSizeMax = 1) { }

	public abstract void DrawArrowCap(int controlID, Vector3 pos, Quaternion rot, float size) { }

	public void DrawBothArrows(Camera camera, Vector3 v0, Vector3 v1) { }

	public abstract void DrawCircleCap(Vector3 pos, Quaternion rot, float size) { }

	public abstract void DrawCube(Vector3 pos, float size) { }

	public abstract void DrawCylinder(Vector3 pos, Quaternion rot, float size) { }

	public abstract void DrawDotCap(Vector3 pos, Quaternion rot, float size) { }

	public abstract void DrawLine(Vector3 p0, Vector3 p1, float thickness = 0) { }

	public abstract void DrawLines(Vector3[] lineSegments, float thickness = 0) { }

	public abstract void DrawLines(Vector3[] points, Int32[] segmentIndices, float thickness = 0) { }

	public void DrawRect2D(Camera camera, Vector2 p0, Vector2 p1, Color faceColor, Color outlineColor) { }

	public abstract void DrawSolidArc(Vector3 center, Vector3 normal, Vector3 from, float angle, float radius) { }

	public abstract void DrawSolidDisc(Vector3 center, Vector3 normal, float radius) { }

	public abstract void DrawSolidRectangleWithOutline(Rect rect, Color faceColor, Color outlineColor) { }

	public abstract void DrawSolidRectangleWithOutline(Vector3[] verts, Color faceColor, Color outlineColor) { }

	public abstract void DrawSphere(Vector3 pos, float radius) { }

	public abstract void DrawText(Vector3 pos, string text, Color color, int fontSize, TextAnchor alignment = 0) { }

	public void DrawTextWithBackRect(Camera camera, Vector3 pos, string text, Color backColor, int fontSize) { }

	public abstract void DrawWireDisc(Vector3 center, Vector3 normal, float radius) { }

	public abstract void EndGUI() { }

	public abstract Color get_HandleColor() { }

	[CompilerGenerated]
	public static Vector2 get_ScreenScaledFactor() { }

	public abstract Color get_SelectedColor() { }

	public abstract Color get_XAxisColor() { }

	public abstract Color get_YAxisColor() { }

	public abstract Color get_ZAxisColor() { }

	public abstract Color GetColor() { }

	public static float GetHandleSize(Matrix4x4 matrix, Vector3 position, float pixelSize) { }

	public abstract float GetHandleSize(Vector3 position) { }

	public abstract Matrix4x4 GetMatrix() { }

	public abstract Color GetSelectedColor() { }

	public abstract void Label(Vector3 position, string text, GUIStyle style = null) { }

	public abstract bool PositionHandle(Vector3 pos, Quaternion rot, out Vector3 newPos) { }

	public abstract bool RotationHandle(Quaternion rot, Vector3 pos, out Quaternion newRot) { }

	public abstract bool ScaleHandle(Vector3 scale, Vector3 pos, Quaternion rot, float size, out Vector3 newScale) { }

	public abstract void set_HandleColor(Color value) { }

	[CompilerGenerated]
	public static void set_ScreenScaledFactor(Vector2 value) { }

	public abstract void SetColor(Color color) { }

	public abstract void SetMatrix(Matrix4x4 matrix) { }

	public abstract void SetZTest(CompareFunction compareFun) { }

}

