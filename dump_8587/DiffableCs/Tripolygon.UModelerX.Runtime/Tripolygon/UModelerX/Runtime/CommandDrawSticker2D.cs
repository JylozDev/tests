namespace Tripolygon.UModelerX.Runtime;

public class CommandDrawSticker2D : HistoryCommand
{
	public List<Vector2> positions; //Field offset: 0x20
	public List<Single> rotations; //Field offset: 0x28
	public List<Single> decalsizes; //Field offset: 0x30
	public List<Color> colors; //Field offset: 0x38
	public Texture texture; //Field offset: 0x40
	[SerializeField]
	private SelectionSnapshot selectionBeforeSnapshot; //Field offset: 0x48

	public CommandDrawSticker2D() { }

	public CommandDrawSticker2D(int layerid, string channel, Vector3 brushposition, float rotation, float size, Texture texture, Color color, SelectionSnapshot selectionBefore = null) { }

	public bool Combine(Vector3 brushPosition, float rotation, float size, Texture texture, Color color) { }

	private void DrawSticker2D(TexturePaintData texturePaintData, RenderTexture target) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	public virtual void ExecuteForPreview(TexturePaintData texturePaintData, RenderTexture target) { }

}

