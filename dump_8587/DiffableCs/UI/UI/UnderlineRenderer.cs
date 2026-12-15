namespace UI;

[RequireComponent(typeof(CanvasRenderer))]
public class UnderlineRenderer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<TMP_CharacterInfo, Single> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal float <DrawUnderlineMesh>b__14_0(TMP_CharacterInfo x) { }

	}

	private struct SpecialCharacter
	{
		public TMP_Character Character; //Field offset: 0x0
		public TMP_FontAsset FontAsset; //Field offset: 0x8

		public SpecialCharacter(TMP_Character character) { }

	}

	[SerializeField]
	private TMP_FontAsset _font; //Field offset: 0x20
	[SerializeField]
	private float _padding; //Field offset: 0x28
	[SerializeField]
	private float _thickness; //Field offset: 0x2C
	private CanvasRenderer _canvasRenderer; //Field offset: 0x30
	private SpecialCharacter _underline; //Field offset: 0x38
	private Transform _transform; //Field offset: 0x48
	private TMP_MeshInfo _meshInfo; //Field offset: 0x50
	private Mesh _mesh; //Field offset: 0xA0
	private Material _underlineMaterial; //Field offset: 0xA8

	public UnderlineRenderer() { }

	private void Awake() { }

	public void DrawUnderlineMesh(TMP_TextInfo textInfo, int first, int last) { }

	private void GetUnderlineSpecialCharacter(TMP_FontAsset fontAsset) { }

	private void OnDestroy() { }

	private Vector2 PackUV(float x, float y, float scale) { }

	public void SetMaterial(Material material) { }

	public void SetPosition(Vector3 position) { }

	public void UnsetUnderline() { }

}

