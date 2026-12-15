namespace Tripolygon.UModelerX.Runtime;

public class CommandGradient : HistoryCommand
{
	public Vector2 startUV; //Field offset: 0x20
	public Vector2 endUV; //Field offset: 0x28
	public Gradient gradient; //Field offset: 0x30
	private RenderTexture selectionMask; //Field offset: 0x38
	private Vector2 selectionMaskOffset; //Field offset: 0x40
	private bool _preparedMaskFromContext; //Field offset: 0x48
	[SerializeField]
	private SelectionSnapshot selectionBeforeSnapshot; //Field offset: 0x50
	public Byte[] selectionBeforeContentBytes; //Field offset: 0x58

	public CommandGradient() { }

	public CommandGradient(int layerid, string channel, Vector2 startUV, Vector2 endUV, Gradient gradient, Vector2 selectionMaskOffset, RenderTexture selectionMask = null, SelectionSnapshot selectionBefore = null) { }

	private void ApplySelectionMask(RenderTexture source, RenderTexture target, RenderTexture mask, Vector2 maskOffset) { }

	private void DrawGradient(RenderTexture source, RenderTexture maintex) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	public virtual void ExecuteForPreview(TexturePaintData data, RenderTexture target) { }

	private ValueTuple<RenderTexture, Vector2, Boolean> GetEffectiveSelectionMask(TexturePaintData data) { }

}

