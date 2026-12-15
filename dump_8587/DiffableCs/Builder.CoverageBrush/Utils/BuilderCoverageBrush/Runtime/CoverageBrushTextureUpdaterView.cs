namespace Utils.BuilderCoverageBrush.Runtime;

[ExecuteInEditMode]
public class CoverageBrushTextureUpdaterView : MonoBehaviour
{
	private const string AnisotropicFilteringForcedOn = "_ANISOTROPIC_FILTERING_FORCED_ON"; //Field offset: 0x0
	private static readonly int CoverageTexture; //Field offset: 0x0
	private static readonly int CoverageTextureOffsetWS; //Field offset: 0x4
	private static readonly int CoverageTextureSizeWS; //Field offset: 0x8
	[SerializeField]
	private Texture2D _texture; //Field offset: 0x20
	[SerializeField]
	private Vector2 _textureOffsetWS; //Field offset: 0x28
	[SerializeField]
	private float _textureSizeWS; //Field offset: 0x30

	private static CoverageBrushTextureUpdaterView() { }

	public CoverageBrushTextureUpdaterView() { }

	public void Initialize(Texture2D texture, Vector2 textureOffsetWS, float textureSizeWS) { }

	public static void SetShaderUniforms(Texture2D texture, Vector2 textureOffsetWS, float textureSizeWS) { }

	private void Update() { }

}

