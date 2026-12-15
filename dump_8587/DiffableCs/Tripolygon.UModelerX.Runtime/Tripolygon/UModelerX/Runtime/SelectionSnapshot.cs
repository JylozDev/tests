namespace Tripolygon.UModelerX.Runtime;

public class SelectionSnapshot
{
	public int layerId; //Field offset: 0x10
	public string channel; //Field offset: 0x18
	public List<Vector2> polygonPoints; //Field offset: 0x20
	public Byte[] baseBytes; //Field offset: 0x28
	public Byte[] contentBytes; //Field offset: 0x30
	public Byte[] maskPixels; //Field offset: 0x38
	public RenderTexture baseRT; //Field offset: 0x40
	public RenderTexture contentRT; //Field offset: 0x48
	public RenderTexture maskRT; //Field offset: 0x50
	private Texture2D maskCache; //Field offset: 0x58
	public Vector2 offsetUV; //Field offset: 0x60
	public float rotation; //Field offset: 0x68
	public Vector2 center; //Field offset: 0x6C
	public Vector2 scale; //Field offset: 0x74
	public Vector2 anchor; //Field offset: 0x7C
	public Vector2[] quadCorners; //Field offset: 0x88
	public Matrix4x4 contentToWorld; //Field offset: 0x90

	public Matrix4x4 ContentToWorld
	{
		 get { } //Length: 1315
	}

	public static SelectionSnapshot Empty
	{
		 get { } //Length: 68
	}

	public bool HasTransform
	{
		 get { } //Length: 248
	}

	public bool IsActive
	{
		 get { } //Length: 69
	}

	public SelectionSnapshot() { }

	public SelectionSnapshot(List<Vector2> polygonPoints) { }

	public void Clear() { }

	public void ClearTextureCache() { }

	public SelectionSnapshot Clone(bool includeBytes = true) { }

	public static Byte[] CombineMaskBytesAdd(Byte[] current, Byte[] newMask, int resolution) { }

	public static Byte[] CombineMaskBytesAdd(Byte[] current, Byte[] newMask, int width, int height) { }

	public static Byte[] CombineMaskBytesSubtract(Byte[] current, Byte[] newMask, int resolution) { }

	public static Byte[] CombineMaskBytesSubtract(Byte[] current, Byte[] newMask, int width, int height) { }

	public static Matrix4x4 ComputeHomography(Vector2[] src, Vector2[] dst) { }

	public bool ContainsPoint(Vector2 point) { }

	private bool ContainsPointViaMask(Vector2 point) { }

	private void EnsureCpuMaskCache() { }

	public Matrix4x4 get_ContentToWorld() { }

	public static SelectionSnapshot get_Empty() { }

	public bool get_HasTransform() { }

	public bool get_IsActive() { }

	public Rect GetBounds() { }

	public Vector2 GetBoundsCenter() { }

	public static List<Vector2> GetMaskBoundingBoxPolygon(Byte[] pixels, int resolution) { }

	public static List<Vector2> GetMaskBoundingBoxPolygon(Byte[] pixels, int width, int height) { }

	public static Byte[] InvertMaskBytes(Byte[] pixels, int resolution) { }

	public static Byte[] InvertMaskBytes(Byte[] pixels, int width, int height) { }

	private static bool IsPointInPolygon(Vector2 point, List<Vector2> polygon) { }

	public bool IsValid(int lid, string ch) { }

	public static Matrix4x4 MakeRotation2D(float rad, Vector2 pivot) { }

	public static Matrix4x4 MakeScale2D(Vector2 scale, Vector2 pivot) { }

	public static Matrix4x4 MakeShear2D(float shearX, float shearY, Vector2 pivot) { }

	public static Matrix4x4 MakeTranslation2D(Vector2 t) { }

	public static Matrix4x4 OldParamsToMatrix(Vector2 offsetUV, Vector2 center, Vector2 anchor, float rotation, Vector2 scale) { }

	public void ReleaseContentRT() { }

	public void ReleaseMaskRT() { }

	public void ReleaseRT() { }

	public void ResetTransform() { }

	private static Single[] SolveLinearSystem8x8(Single[] A, Single[] b) { }

}

