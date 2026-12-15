namespace Tripolygon.UModelerX.Runtime;

public static class EditorMaterials
{
	private static bool isInitialized; //Field offset: 0x0
	public const string uvFaceShaderName = "Hidden/UModelerX/DrawUVFace"; //Field offset: 0x0
	public const string uvEdgeGeometryPaintingShaderName = "Hidden/UModelerX/DrawUVEdgeGeometryPainting"; //Field offset: 0x0
	public const string uvEdgePaintingShaderName = "Hidden/UModelerX/DrawUVEdgePainting"; //Field offset: 0x0
	public const string uvEdgeGeometryShaderName = "Hidden/UModelerX/DrawUVEdgeGeometry"; //Field offset: 0x0
	public const string uvVertexGeometryShaderName = "Hidden/UModelerX/DrawUVVertexGeometry"; //Field offset: 0x0
	public const string uvVertexShaderName = "Hidden/UModelerX/DrawUVVertex"; //Field offset: 0x0
	public const string faceShaderName = "Hidden/UModelerX/DrawFace"; //Field offset: 0x0
	public const string uvEdgeShaderName = "Hidden/UModelerX/DrawUVEdge"; //Field offset: 0x0
	public const string vertexGeometryShaderName = "Hidden/UModelerX/DrawVertexGeometry"; //Field offset: 0x0
	public const string edgeShaderName = "Hidden/UModelerX/DrawEdge"; //Field offset: 0x0
	public const string normalLineGeometryShaderName = "Hidden/UModelerX/DrawNormalLineGeometry"; //Field offset: 0x0
	public const string edgeGeometryShaderName = "Hidden/UModelerX/DrawEdgeGeometry"; //Field offset: 0x0
	public const string normalLineShaderName = "Hidden/UModelerX/DrawNormalLine"; //Field offset: 0x0
	public const string vertexShaderName = "Hidden/UModelerX/DrawVertex"; //Field offset: 0x0
	private static bool isGeometryShadersSupported; //Field offset: 0x1
	private static Material edgePickerMaterial; //Field offset: 0x8
	private static Material facePickerMaterial; //Field offset: 0x10
	private static Material vertexPickerMaterial; //Field offset: 0x18
	private static Shader vertexShader; //Field offset: 0x20
	private static Shader edgeShader; //Field offset: 0x28
	private static Shader normalLineShader; //Field offset: 0x30
	private static Shader faceShader; //Field offset: 0x38
	private static Material vertexShaderMaterial; //Field offset: 0x40
	private static Material edgeShaderMaterial; //Field offset: 0x48
	private static Material normalLineShaderMaterial; //Field offset: 0x50
	private static Material faceShaderMaterial; //Field offset: 0x58
	private static Shader uvVertexShader; //Field offset: 0x60
	private static Shader uvEdgeShader; //Field offset: 0x68
	private static Shader uvEdgePaintingShader; //Field offset: 0x70
	private static Shader uvFaceShader; //Field offset: 0x78
	private static Material uvVertexShaderMaterial; //Field offset: 0x80
	private static Material uvEdgeShaderMaterial; //Field offset: 0x88
	private static Material uvEdgePaintingShaderMaterial; //Field offset: 0x90
	private static Material uvFaceShaderMaterial; //Field offset: 0x98
	private static Material defaultMaterial; //Field offset: 0xA0
	private static Material xRayMaterial; //Field offset: 0xA8
	private static Material checkeredMaterial; //Field offset: 0xB0
	private static Material rulerMaterial; //Field offset: 0xB8
	private static Material backfaceMaterial; //Field offset: 0xC0
	private static Material colorSpaceMaterial; //Field offset: 0xC8
	private static Material colorPaintMaterial; //Field offset: 0xD0
	private static Material paintPreviewMaterial; //Field offset: 0xD8
	private static Material paintPreview2Material; //Field offset: 0xE0
	private static Material sceneAIGeneratingMaterial; //Field offset: 0xE8
	private static Material paintingCheckeredMaterial; //Field offset: 0xF0

	public static Material BackfaceMaterial
	{
		 get { } //Length: 193
	}

	public static Material CheckeredMaterial
	{
		 get { } //Length: 193
	}

	public static Material ColorPaintMaterial
	{
		 get { } //Length: 193
	}

	public static Material ColorSpaceMaterial
	{
		 get { } //Length: 193
	}

	public static Material DefaultMaterial
	{
		 get { } //Length: 64
	}

	internal static Material EdgePickerMaterial
	{
		internal get { } //Length: 187
	}

	public static Material EdgeShaderMaterial
	{
		 get { } //Length: 187
	}

	internal static Material FacePickerMaterial
	{
		internal get { } //Length: 187
	}

	public static Material FaceShaderMaterial
	{
		 get { } //Length: 187
	}

	public static bool GeometryShadersSupported
	{
		 get { } //Length: 62
	}

	public static Material NormalLineShaderMaterial
	{
		 get { } //Length: 187
	}

	public static Material PaintingCheckeredMaterial
	{
		 get { } //Length: 193
	}

	public static Material PaintPreview2Material
	{
		 get { } //Length: 193
	}

	public static Material PaintPreviewMaterial
	{
		 get { } //Length: 193
	}

	public static Material RulerMaterial
	{
		 get { } //Length: 193
	}

	public static Material SceneAIGeneratingMaterial
	{
		 get { } //Length: 193
	}

	public static Material UVEdgePaintingShaderMaterial
	{
		 get { } //Length: 193
	}

	public static Material UVEdgeShaderMaterial
	{
		 get { } //Length: 193
	}

	public static Material UVFaceShaderMaterial
	{
		 get { } //Length: 193
	}

	public static Material UVVertexShaderMaterial
	{
		 get { } //Length: 193
	}

	internal static Material VertexPickerMaterial
	{
		internal get { } //Length: 187
	}

	public static Material VertexShaderMaterial
	{
		 get { } //Length: 187
	}

	public static Material XRayMaterial
	{
		 get { } //Length: 193
	}

	private static void CheckAndLoad(Material material) { }

	public static Material get_BackfaceMaterial() { }

	public static Material get_CheckeredMaterial() { }

	public static Material get_ColorPaintMaterial() { }

	public static Material get_ColorSpaceMaterial() { }

	public static Material get_DefaultMaterial() { }

	internal static Material get_EdgePickerMaterial() { }

	public static Material get_EdgeShaderMaterial() { }

	internal static Material get_FacePickerMaterial() { }

	public static Material get_FaceShaderMaterial() { }

	public static bool get_GeometryShadersSupported() { }

	public static Material get_NormalLineShaderMaterial() { }

	public static Material get_PaintingCheckeredMaterial() { }

	public static Material get_PaintPreview2Material() { }

	public static Material get_PaintPreviewMaterial() { }

	public static Material get_RulerMaterial() { }

	public static Material get_SceneAIGeneratingMaterial() { }

	public static Material get_UVEdgePaintingShaderMaterial() { }

	public static Material get_UVEdgeShaderMaterial() { }

	public static Material get_UVFaceShaderMaterial() { }

	public static Material get_UVVertexShaderMaterial() { }

	internal static Material get_VertexPickerMaterial() { }

	public static Material get_VertexShaderMaterial() { }

	public static Material get_XRayMaterial() { }

	private static Material GetBackfaceMaterial() { }

	private static Material GetChecekeredMaterial() { }

	private static Material GetDefaultMaterial() { }

	private static Material GetRulerMaterial() { }

	private static Material GetXRayMaterial() { }

	private static void Init() { }

	private static void LoadMaterials() { }

}

