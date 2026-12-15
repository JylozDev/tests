namespace Tripolygon.UModelerX.Runtime;

public class TexturePaintUtility
{
	private enum EditorMaterialPass : int
	{
		DecalPaint = 0,
		LayerComposite = 1,
		CopyValue = 2,
		TextureComposite = 3,
		TextureCompositeTransparent = 4,
		Clear = 5,
		ThumbnailBackground = 6,
		BitMaskFillRect = 7,
		PaintLineBrush = 8,
		CopyGreaterAlpha = 9,
		TexturePaintBlend = 10,
		SolidColorMasking = 11,
		DilationPixel = 12,
		ApplyDilation = 13,
		Masking = 14,
		SelectionMaskComposite = 15,
		SelectionMoveOffset = 16,
		BlitUVOffset = 17,
		OverlayAlphaComposite = 18,
		OverlayAlphaCompositeWithSelectionTransform = 19,
		TextureOverlay = 20,
		PaintBrushArray = 21,
		NormalFromHeight = 22,
		Brightness = 23,
		HSV = 24,
		Blur = 25,
		OldPaintBrush = 26,
		OldPaintBrushArray = 27,
		Gradient = 28,
		TexturePreBake = 29,
		TexturePreUVPadding = 30,
		TexturePostBake = 31,
		InvertColor = 32,
		CopyMultiplyAlpha = 33,
		CopyTexture = 34,
		BlendPreview = 35,
		BlendChannelMask = 36,
		ShapeRect = 37,
		ShapeEllipse = 38,
		ShapeLine = 39,
	}

	private class TextureRenderingHelper : IDisposable
	{
		private static Dictionary<EditorMaterialPass, Material> materials; //Field offset: 0x0
		private RenderTexture bak; //Field offset: 0x10
		private Material material; //Field offset: 0x18
		private bool matrixHold; //Field offset: 0x20

		private static TextureRenderingHelper() { }

		public TextureRenderingHelper(EditorMaterialPass pass, bool matrixHold = true) { }

		public void Blit(Texture src, RenderTexture dest) { }

		public void BlitBlur(Texture src, RenderTexture dest) { }

		public override void Dispose() { }

		internal static Material GetEditorMaterial(EditorMaterialPass pass) { }

		private static string GetShaderNameForPass(EditorMaterialPass pass) { }

		public void SetColor(string name, Color value) { }

		public void SetColorArray(string name, Color[] value) { }

		public void SetFloat(string name, float value) { }

		public void SetFloatArray(string name, Single[] value) { }

		public void SetInt(string name, int value) { }

		public void SetMatrix(string name, Matrix4x4 value) { }

		public void SetPass(int passIndex = 0) { }

		public void SetTexture(string name, Texture value) { }

		public void SetVector(string name, Vector4 value) { }

		public void SetVectorArray(string name, Vector4[] value) { }

	}

	private static Single[] _size; //Field offset: 0x0
	private const int maxBrush = 64; //Field offset: 0x0
	private static Vector4[] _position; //Field offset: 0x8
	private static Color[] _color; //Field offset: 0x10

	private static TexturePaintUtility() { }

	public TexturePaintUtility() { }

	public static void AccumulateEraseBrush2DMask(RenderTexture targetMask, IList<Vector3> position, IList<Single> brushsize, IList<Color> color, int brushOffset, int brushCount, Vector3 cameraposition, Vector3 cameradirection, Vector3 cameraup, float brushshape, float hardness, int iso, int frontOnly) { }

	public static void AddRepeated(List<T> list, T value, int count) { }

	public static void ApplyCornerPadder(RenderTexture mask, int resolution, List<Vector2> cornerPositionsPixel, float radiusPixels) { }

	public static void ApplyCornerPadder(RenderTexture mask, int width, int height, List<Vector2> cornerPositionsPixel, float radiusPixels) { }

	public static void ApplyEraseMask(RenderTexture target, Texture eraseMask) { }

	public static void BlendTextureWithChannelMask(RenderTexture target, RenderTexture baseTexture, int channelType, Vector4 mask) { }

	public static void BlitAdditive(RenderTexture target, Texture texture) { }

	public static void BlitBlur(RenderTexture target, Texture src, float radius) { }

	public static void BlitBrightness(RenderTexture target, Texture src, float brightness, float contrast) { }

	public static void BlitChannelTextureToPreview(RenderTexture source, RenderTexture target, Color blendColor) { }

	public static void BlitEmptyAsWhite(RenderTexture target, Texture src) { }

	private static void BlithCopyGreaterAlpha(RenderTexture target, Texture srcA, Texture srcB) { }

	public static void BlitHSV(RenderTexture target, Texture src, float hue, float saturation, float lightness) { }

	public static void BlitLayerBlend(RenderTexture target, Texture srcTex, Texture blend, BlendType blendmode, Vector4 tilingoffset, Color color, Texture masktex, float rotation = 0) { }

	public static void BlitNormalFromHeight(RenderTexture target, Texture src, float heightAsNormalStrength) { }

	public static void BlitOverlayAlphaComposite(RenderTexture target, Texture baseTex, Texture overlayTex) { }

	public static void BlitOverlayAlphaCompositeWithSelectionTransform(RenderTexture target, Texture baseTex, Texture contentTex, Matrix4x4 worldToContent) { }

	public static void BlitRedChannelAsGray(RenderTexture target, Texture src) { }

	public static void BlitRGB(RenderTexture target, Texture src) { }

	public static void BlitSelectionMaskComposite(RenderTexture target, Texture baseTex, Texture overlayTex, RenderTexture maskTex, Vector2 maskOffset, bool useOverlayAlpha = false) { }

	public static void BlitSelectionMoveOffset(RenderTexture target, Texture source, RenderTexture maskTex, Vector2 offsetUV) { }

	public static void BlitTextureDilation(int dilationpixel, bool clearedge, RenderTexture maintex, RenderTexture masktex) { }

	public static void BlitTextureDilation(RenderTexture target, RenderTexture src) { }

	private static void BlitTexturePaintBlend(RenderTexture target, Texture src, bool eraseMode, Color color) { }

	public static void BlitWithChannelType(RenderTexture target, Texture src, int channelType) { }

	public static void BlitWithInvertColor(RenderTexture target, Texture source) { }

	public static void BlitWithSelectionMask(RenderTexture target, RenderTexture source, RenderTexture mask) { }

	public static void BlitWithUVOffset(RenderTexture target, Texture source, Vector2 offsetUV) { }

	private static void BuildBrush2DMask(RenderTexture targetMask, RenderTexture source, IList<Vector3> position, IList<Single> size, IList<Color> colors, int brushOffset, int brushCount, float w, float h, Vector3 cameraposition, Vector3 cameradirection, Vector3 cameraup, float brushshape, float hardness, int iso, int frontOnly) { }

	private static void BuildEraser2DMask(RenderTexture targetMask, IList<Vector3> position, IList<Single> size, IList<Color> colors, int brushOffset, int brushCount, float w, float h, Vector3 cameraposition, Vector3 cameradirection, Vector3 cameraup, float brushshape, float hardness, int iso, int frontOnly) { }

	public static void ClearCheckboardAsBackground(RenderTexture target) { }

	public static void ClearTextureWithAlpha(RenderTexture target, Color color) { }

	private static bool ColorsSimilar(Color a, Color b, float tolerance) { }

	public static Texture2D ConvertRenderTextureToTexture2D(RenderTexture sourceTexture, bool isLinear = false) { }

	public static void CopySelectionMaskToBytes(RenderTexture mask, out Byte[] pixels) { }

	public static void CopyTexture(Texture source, RenderTexture target) { }

	public static void CreatePolygonMask(RenderTexture maskTexture, List<Vector2> points, int width, int height, Vector2 offset) { }

	public static void CreatePolygonMask(RenderTexture maskTexture, List<Vector2> points, int resolution, Vector2 offset) { }

	public static RenderTexture CreateSelectionMaskFromBytes(int resolution, Byte[] pixels) { }

	public static RenderTexture CreateSelectionMaskFromBytes(int width, int height, Byte[] pixels) { }

	public static void DrawBrush2D(RenderTexture target, RenderTexture sourceTexture, Vector3 position, float brushsize, Color brushcolor, float w, float h, Vector3 cameraposition, Vector3 cameradirection, Vector3 cameraup, float brushshape, float hardness, int iso, int frontOnly) { }

	public static void DrawBrush2DArray(RenderTexture target, RenderTexture source, IList<Vector3> position, IList<Single> size, IList<Color> colors, int brushOffset, int brushCount, float w, float h, Vector3 cameraposition, Vector3 cameradirection, Vector3 cameraup, float brushshape, float hardness, int iso, int frontOnly) { }

	public static void DrawBrushArrayWithMesh(RenderTexture target, RenderTexture source, IList<Vector3> position, IList<Single> size, IList<Color> colors, int brushOffset, int brushCount, Mesh mesh, int materialIndex, float w, float h, Vector3 cameraposition, Vector3 cameradirection, Vector3 cameraup, float brushshape, float hardness, int iso, int frontOnly, bool lineMode, bool eraseMode) { }

	public static void DrawBrushWithMesh(RenderTexture target, RenderTexture source, Vector3 position, float brushsize, Color brushcolor, Mesh mesh, int materialIndex, float w, float h, Vector3 cameraposition, Vector3 cameradirection, Vector3 cameraup, float brushshape, float hardness, int iso, int frontOnly) { }

	public static void DrawColorWithFaceMaskAndMesh(RenderTexture target, Color color, Texture maskTexture, Mesh mesh, int materialIndex) { }

	public static void DrawMaskWithMesh(RenderTexture target, Mesh mesh, int materialIndex) { }

	public static void DrawShapeEllipse(RenderTexture source, RenderTexture target, Vector4 shapeRect, float strokeWidth, Color strokeColor, Color fillColor, int strokeStyle, float dashLen, float gapLen, Vector2 texSize) { }

	public static void DrawShapeLine(RenderTexture source, RenderTexture target, Vector2 lineStart, Vector2 lineEnd, float strokeWidth, Color strokeColor, int strokeStyle, float dashLen, float gapLen, Vector2 texSize, int lineCap = 0) { }

	public static void DrawShapeRect(RenderTexture source, RenderTexture target, Vector4 shapeRect, float cornerRadius, float strokeWidth, Color strokeColor, Color fillColor, int strokeStyle, float dashLen, float gapLen, Vector2 texSize) { }

	public static void DrawSticker2D(RenderTexture target, Vector2 position, float rotation, float size, Texture srctexture, Color color, Texture masktexture) { }

	public static void DrawStickerArray2D(RenderTexture target, IList<Vector2> position, IList<Single> rotation, IList<Single> size, Texture srctexture, IList<Color> color, Texture masktexture) { }

	public static void DrawStickerArrayWithMesh(RenderTexture target, IList<Vector3> position, IList<Vector3> normals, IList<Single> rotation, IList<Vector3> size, IList<Color> color, Texture srctexture, Texture masktexture, Mesh mesh, int materialIndex, Vector3 cameraposition, Vector3 cameradirection, int iso, int frontOnly) { }

	public static void DrawStickerWithMesh(RenderTexture target, Vector3 position, Vector3 normal, float rotation, Vector3 size, Color color, Texture srctexture, Texture masktexture, Mesh mesh, int materialIndex, Vector3 cameraposition, Vector3 cameradirection, int iso, int frontOnly) { }

	public static void DrawTextureReplace(RenderTexture target, Rect rect, Texture texture) { }

	public static void DrawTextureWithGL(Texture tex, List<Vector2> points, List<Vector2> uvs) { }

	public static void DrawTextureWithGL(Texture tex, int alphatype, float xMin, float xMax, float yMin, float yMax, float uMin, float uMax, float vMin, float vMax) { }

	public static void EraseBrush2DArray(RenderTexture target, RenderTexture source, IList<Vector3> position, IList<Single> brushsize, IList<Color> color, int brushOffset, int brushCount, float w, float h, Vector3 cameraposition, Vector3 cameradirection, Vector3 cameraup, float brushshape, float hardness, int iso, int frontOnly) { }

	public static void EraseBrushArrayWithMesh(RenderTexture target, RenderTexture source, Vector3[] position, Single[] brushsize, Color[] color, int brushOffset, int brushCount, Mesh mesh, int materialIndex, Vector3 cameraposition, Vector3 cameradirection, Vector3 cameraup, float brushshape, float hardness, int iso, int frontOnly) { }

	public static void EraseWithFaceMaskAndMesh(RenderTexture target, Texture maskTexture, Mesh mesh, int materialIndex) { }

	public static void FillMaskTexture(RenderTexture maskRT, Byte[] maskBytes) { }

	public static Byte[] FloodFillByColor(RenderTexture source, int seedX, int seedY, float tolerance) { }

	public static void Gradient(RenderTexture source, RenderTexture target, Vector2 startUV, Vector2 endUV, Gradient gradient) { }

	public static bool IsMaterialInitialized() { }

	public static void LoadPngBytesToRenderTexture(Byte[] pngBytes, RenderTexture target, bool isLinear = false) { }

	public static void LoadRawBytesToRenderTexture(Byte[] rawBytes, int width, int height, RenderTexture target, bool isLinear = false) { }

	public static void OldDrawBrushArray(RenderTexture target, Vector3[] position, Single[] brushsize, Color[] color, Mesh mesh, int materialIndexToUse, Vector3 cameraposition, Vector3 cameradirection, Vector3 cameraup, float brushshape, float hardness, int iso, int frontOnly, bool textureSpace, float w = 1, float h = 1) { }

	public static void OldEraseBrush(RenderTexture target, Vector3 position, float brushsize, Color color, Mesh mesh, int materialIndexToUse, Vector3 cameraposition, Vector3 cameradirection, Vector3 cameraup, float brushshape, float hardness, int iso, int frontOnly, bool textureSpace) { }

	private static Color PremultiplyShapeColorForShader(Color uiColor) { }

	private static bool RequiresTemporarySource(Texture source, RenderTexture target) { }

	private static void SafeBlit(Texture source, RenderTexture target, Material material, int pass) { }

	private static void SafeBlit(Texture source, RenderTexture target, Material material) { }

	private static void SafeBlit(Texture source, RenderTexture target) { }

	public static Byte[] SelectByColorSimilar(RenderTexture source, int seedX, int seedY, float tolerance) { }

	private static void SetShapeShaderPremultipliedColor(TextureRenderingHelper helper, string propertyName, Color uiColor) { }

	public static void TextureBake(RenderTexture target, Texture source, Mesh mesh, int materialIndex) { }

	public static void TextureBakeBefore(RenderTexture target, Texture source, Mesh mesh, int materialIndex) { }

	public static void TexturePreUVPadding(RenderTexture target, Texture source, Mesh mesh, int materialIndex) { }

	private static Color ToLinearIfNeeded(Color srgbColor) { }

}

