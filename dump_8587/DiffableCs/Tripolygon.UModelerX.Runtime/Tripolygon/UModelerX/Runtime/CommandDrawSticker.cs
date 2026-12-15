namespace Tripolygon.UModelerX.Runtime;

public class CommandDrawSticker : HistoryCommand
{
	public Vector3 cameraposition; //Field offset: 0x20
	public Vector3 cameradirection; //Field offset: 0x2C
	public Texture texture; //Field offset: 0x38
	public bool frontonly; //Field offset: 0x40
	public bool iso; //Field offset: 0x41
	public List<Vector3> positions; //Field offset: 0x48
	public List<Single> rotations; //Field offset: 0x50
	public List<Vector3> normals; //Field offset: 0x58
	public List<Vector3> decalsizes; //Field offset: 0x60
	public List<Color> colors; //Field offset: 0x68

	public CommandDrawSticker() { }

	public CommandDrawSticker(string channel, int layerid, Vector3 cameraposition, Vector3 cameradirection, Vector3 position, float rotation, Vector3 normal, Vector3 decalsize, Texture texture, Color color, bool frontonly) { }

	public bool Combine(Vector3 brushPosition, Vector3 normal, float rotation, Vector3 size, Vector3 cameraPosition, Vector3 cameraDirection, bool isIso, Texture texture, Color color) { }

	private void DrawSticker(TexturePaintData texturePaintData, RenderTexture target) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

	public virtual void ExecuteForPreview(TexturePaintData texturePaintData, RenderTexture target) { }

}

