namespace Game.Global.MaterialTweenAnimations;

public class MaterialEmissionTweenAnimation : TweenAnimation
{
	private static readonly int _emissionColorID; //Field offset: 0x0
	private static MaterialPropertyBlock _propBlock; //Field offset: 0x8
	[SerializeField]
	private MaterialInstanceProvider _materialInstanceProvider; //Field offset: 0x40
	[Header("Основной меш рендерер и его лоды с тем же материалом")]
	[SerializeField]
	private MeshRenderer[] _meshRenderers; //Field offset: 0x48
	[ColorUsage(True, True)]
	[SerializeField]
	private Color _from; //Field offset: 0x50
	[ColorUsage(True, True)]
	[SerializeField]
	private Color _to; //Field offset: 0x60
	private Material _materialInstance; //Field offset: 0x70

	private static MaterialEmissionTweenAnimation() { }

	public MaterialEmissionTweenAnimation() { }

	protected virtual void Awake() { }

	protected virtual void OnDestroy() { }

	protected virtual void SetAnimationProgress(float progress) { }

	private void SetupDataUsingMaterial(Color color) { }

	private void SetupDataUsingMPB(Color color) { }

	private void SetupMaterialInstance(Renderer rend) { }

	private void SetValue(Color value) { }

}

