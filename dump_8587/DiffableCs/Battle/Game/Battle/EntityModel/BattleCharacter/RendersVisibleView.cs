namespace Game.Battle.EntityModel.BattleCharacter;

public class RendersVisibleView : MonoBehaviour, ISharedRendererProvider
{
	internal enum Mode : int
	{
		Visible = 0,
		ShadowsOnly = 1,
		NoShadows = 2,
		Invisible = 3,
	}

	private static readonly Dictionary<Material, Material> _dictionary; //Field offset: 0x0
	private static readonly List<Material> _sharedMaterialsBuffer; //Field offset: 0x8
	[SerializeField]
	private Renderer[] _renderers; //Field offset: 0x20
	[SerializeField]
	private Renderer[] _excludeChangeShadowCastingRenderers; //Field offset: 0x28

	private static RendersVisibleView() { }

	public RendersVisibleView() { }

	public override List<Renderer> GetRenderers() { }

	public List<Material> GroupRenderersByMaterials() { }

	private bool IsAvaiableChangeShadowCasting(Renderer renderer) { }

	public void SetVisible(Mode mode) { }

}

