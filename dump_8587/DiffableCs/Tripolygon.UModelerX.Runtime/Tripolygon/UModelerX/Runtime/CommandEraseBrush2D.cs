namespace Tripolygon.UModelerX.Runtime;

public class CommandEraseBrush2D : CommandDrawBrush2D
{

	public CommandEraseBrush2D() { }

	public CommandEraseBrush2D(int layerid, string channel, Vector3[] brushpositions, float brushsize, BrushShape brushshape, float hardness, Color color, SelectionSnapshot selectionBefore = null) { }

	public CommandEraseBrush2D(int layerid, string channel, Vector3[] brushpositions, Single[] brushsizes, Color[] colors, BrushShape brushshape, float hardness, SelectionSnapshot selectionBefore = null) { }

	private void ApplyEraseSelectionMask(RenderTexture eraseResult, RenderTexture original, RenderTexture mask) { }

	private void EraseBrush2D(TexturePaintData texturePaintData, RenderTexture maintex, RenderTexture source) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	public virtual void ExecuteForPreview(TexturePaintData texturePaintData, RenderTexture target) { }

}

