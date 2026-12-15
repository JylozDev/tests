namespace Tripolygon.UModelerX.Runtime;

public class CommandDuplicateLayer : HistoryCommand
{
	internal class BackupLayer
	{
		public int layerid; //Field offset: 0x10
		public int groupId; //Field offset: 0x14
		public int insertIndex; //Field offset: 0x18
		public string name; //Field offset: 0x20
		public Type type; //Field offset: 0x28
		public BlendType blendtype; //Field offset: 0x2C
		public int opacity; //Field offset: 0x30
		public List<TexturePaintPropertyBackup> properties; //Field offset: 0x38
		public Vector2 tiling; //Field offset: 0x40
		public Vector2 offset; //Field offset: 0x48
		public Vector3 decalnormal; //Field offset: 0x50
		public Vector3 decalsize; //Field offset: 0x5C
		public float decalrotation; //Field offset: 0x68
		public Vector2 decalposition; //Field offset: 0x6C
		public Vector3 cameraposition; //Field offset: 0x74
		public Vector3 cameradirection; //Field offset: 0x80
		public bool iso; //Field offset: 0x8C
		public string textContent; //Field offset: 0x90
		public string textFontIdentifier; //Field offset: 0x98
		public int textFontSize; //Field offset: 0xA0
		public bool textBold; //Field offset: 0xA4
		public bool textItalic; //Field offset: 0xA5
		public TextAnchor textAlignment; //Field offset: 0xA8
		public Color textColor; //Field offset: 0xAC
		public Vector4 textBoxRect; //Field offset: 0xBC
		public ParametricShapeKind shapeKind; //Field offset: 0xCC
		public Vector2 shapeAnchor; //Field offset: 0xD0
		public Vector2 shapeCurrent; //Field offset: 0xD8
		public float shapeStrokeWidth; //Field offset: 0xE0
		public Color shapeStrokeColor; //Field offset: 0xE4
		public Color shapeFillColor; //Field offset: 0xF4
		public int shapeStrokeStyle; //Field offset: 0x104
		public float shapeCornerRadius; //Field offset: 0x108
		public int shapeLineCap; //Field offset: 0x10C
		public string parametricChannel; //Field offset: 0x110
		public Matrix4x4 parametricContentToWorld; //Field offset: 0x118
		public Vector2[] parametricQuadCorners; //Field offset: 0x158

		public BackupLayer() { }

	}

	internal class TexturePaintPropertyBackup
	{
		public string channel; //Field offset: 0x10
		public Color color; //Field offset: 0x18
		public float value; //Field offset: 0x28
		public Texture filltexture; //Field offset: 0x30

		public TexturePaintPropertyBackup() { }

	}

	[SerializeField]
	private BackupLayer backupLayer; //Field offset: 0x20

	public CommandDuplicateLayer() { }

	public CommandDuplicateLayer(int newLayerId, int originalLayerId, int groupId, TexturePaintData texturePaintData) { }

	private BackupLayer BackupLayerData(TexturePaintLayer layer, int groupId, TexturePaintData texturePaintData) { }

	private void CreateNewLayer(int newLayerId, BackupLayer backupLayer, TexturePaintData texturePaintData) { }

	public virtual void Execute(TexturePaintData texturePaintData) { }

}

