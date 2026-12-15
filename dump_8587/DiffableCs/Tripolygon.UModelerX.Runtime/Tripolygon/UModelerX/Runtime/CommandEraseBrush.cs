namespace Tripolygon.UModelerX.Runtime;

public class CommandEraseBrush : CommandBrush
{
	public bool oldBrush; //Field offset: 0x70

	public CommandEraseBrush() { }

	public CommandEraseBrush(string channel, int layerid, Vector3 cameraposition, Vector3 cameradirection, Vector3[] position, Vector3 cameraup, Single[] brushsize, BrushShape brushshape, float hardness, Color[] colors, bool frontonly, bool iso, bool lineMode, SelectionSnapshot selectionBefore = null) { }

	private void EraseBrush(TexturePaintData texturePaintData, RenderTexture maintex) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	public virtual void ExecuteForPreview(TexturePaintData texturePaintData, RenderTexture target) { }

}

