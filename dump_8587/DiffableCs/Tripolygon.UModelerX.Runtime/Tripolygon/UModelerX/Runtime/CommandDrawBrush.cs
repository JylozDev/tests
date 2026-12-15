namespace Tripolygon.UModelerX.Runtime;

public class CommandDrawBrush : CommandBrush
{
	public bool lineMode; //Field offset: 0x70
	public bool oldBrush; //Field offset: 0x71

	public CommandDrawBrush() { }

	public CommandDrawBrush(string channel, int layerid, Vector3 cameraposition, Vector3 cameradirection, Vector3[] position, Vector3 cameraup, Single[] brushsize, BrushShape brushshape, float hardness, Color[] colors, bool frontonly, bool iso, bool lineMode, SelectionSnapshot selectionBefore = null) { }

	private void DrawBrush(TexturePaintData texturePaintData, RenderTexture maintex, RenderTexture sourceTex) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	public virtual void ExecuteForPreview(TexturePaintData texturePaintData, RenderTexture target) { }

}

