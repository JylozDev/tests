namespace Tripolygon.UModelerX.Runtime;

public class CommandDrawBrush2D : HistoryCommand, ISerializationCallbackReceiver
{
	public Vector3[] position; //Field offset: 0x20
	public Single[] brushsize; //Field offset: 0x28
	public BrushShape brushshape; //Field offset: 0x30
	public float hardness; //Field offset: 0x34
	public Color[] colors; //Field offset: 0x38
	public float size; //Field offset: 0x40
	public bool oldBrush; //Field offset: 0x44
	public List<Vector3> runtimePositions; //Field offset: 0x48
	public List<Single> runtimeSizes; //Field offset: 0x50
	public List<Color> runtimeColors; //Field offset: 0x58
	[SerializeField]
	public SelectionSnapshot selectionBeforeSnapshot; //Field offset: 0x60

	public CommandDrawBrush2D() { }

	public CommandDrawBrush2D(int layerid, string channel, Vector3[] brushpositions, float brushsize, BrushShape brushshape, float hardness, Color color, SelectionSnapshot selectionBefore = null) { }

	public CommandDrawBrush2D(int layerid, string channel, Vector3[] brushpositions, Single[] brushsizes, Color[] colors, BrushShape brushshape, float hardness, SelectionSnapshot selectionBefore = null) { }

	private void ApplySelectionMask(RenderTexture brushResult, RenderTexture original, RenderTexture mask) { }

	private void DrawBrush2D(TexturePaintData texturePaintData, RenderTexture target, RenderTexture source) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	public virtual void ExecuteForPreview(TexturePaintData texturePaintData, RenderTexture target) { }

	protected RenderTexture GetSelectionMask(TexturePaintData data) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

