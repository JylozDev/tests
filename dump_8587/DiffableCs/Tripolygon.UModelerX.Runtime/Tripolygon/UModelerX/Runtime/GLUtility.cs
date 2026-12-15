namespace Tripolygon.UModelerX.Runtime;

public class GLUtility
{
	private static Material previewMaterial; //Field offset: 0x0
	private static Material material; //Field offset: 0x8

	public static Material Material
	{
		 get { } //Length: 588
	}

	public static Material PreviewMaterial
	{
		 get { } //Length: 336
	}

	public GLUtility() { }

	public static void Begin(int mode, bool zTest = true) { }

	public static void Clear(bool clearDepth, bool clearColor, Color backgroundColor, float depth = 1) { }

	public static void DrawCircle(Vector3 p, Vector3 right, Vector3 up, int segment = 20) { }

	public static void DrawCircle(Vector3 p, float r, int segment = 20) { }

	public static void DrawLine(Vector3 v0, Vector3 v1) { }

	public static void DrawQuad(Vector3 v0, Vector3 v1, Vector3 v2, Vector3 v3) { }

	public static void DrawQuadLine(Vector3 v0, Vector3 v1) { }

	public static void DrawTriangle(Vector3 v0, Vector3 v1, Vector3 v2) { }

	public static void End() { }

	public static Material get_Material() { }

	public static Material get_PreviewMaterial() { }

	public static void LoadIdentity() { }

	public static void LoadProjectionMatrix(Matrix4x4 proj) { }

	public static void PopMatrix() { }

	public static void PushMatrix() { }

	public static void SetColor(Color color) { }

	public static void Viewport(Rect pixelRect) { }

}

