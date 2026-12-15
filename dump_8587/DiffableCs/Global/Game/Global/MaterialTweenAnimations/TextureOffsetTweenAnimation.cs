namespace Game.Global.MaterialTweenAnimations;

public class TextureOffsetTweenAnimation : Vector2TweenAnimation
{
	private enum TextureType : int
	{
		BaseMap = 0,
		Emission = 1,
	}

	private static readonly int _baseMapPropertyID; //Field offset: 0x0
	private static readonly int _emissionMapPropertyID; //Field offset: 0x4
	private static MaterialPropertyBlock _propBlock; //Field offset: 0x8
	[SerializeField]
	private TextureType _textureType; //Field offset: 0x50
	[SerializeField]
	private MaterialInstanceProvider _materialInstanceProvider; //Field offset: 0x58
	[Header("Основной меш рендерер и его лоды с тем же материалом")]
	[SerializeField]
	private MeshRenderer[] _meshRenderers; //Field offset: 0x60
	private Material _materialInstance; //Field offset: 0x68
	private int _currentPropertyID; //Field offset: 0x70
	private Vector4 _defaultTilingAndOffset; //Field offset: 0x74

	private static TextureOffsetTweenAnimation() { }

	public TextureOffsetTweenAnimation() { }

	protected virtual void Awake() { }

	private int GetPropertyID(TextureType textureType) { }

	protected virtual void OnDestroy() { }

	private void SetupDataUsingMaterial(Vector2 offset) { }

	private void SetupDataUsingMPB(Vector2 offset) { }

	private void SetupMaterialInstance(Renderer rend) { }

	protected virtual void SetValue(Vector2 offset) { }

}

