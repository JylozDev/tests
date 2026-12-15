namespace Tripolygon.UModelerX.Runtime;

public sealed class TexturePaintFillLayerEditorAdapter : TexturePaintLayerEditorAdapter
{

	[UMProperty(Category = "Fill")]
	public Vector2 Offset
	{
		 get { } //Length: 41
		 set { } //Length: 30
	}

	[UMProperty(Category = "Fill")]
	public float Rotation
	{
		 get { } //Length: 28
		 set { } //Length: 30
	}

	[UMProperty(Category = "Fill")]
	public Vector2 Tiling
	{
		 get { } //Length: 41
		 set { } //Length: 30
	}

	public TexturePaintFillLayerEditorAdapter(TexturePaintLayer layer) { }

	public Vector2 get_Offset() { }

	public float get_Rotation() { }

	public Vector2 get_Tiling() { }

	public void set_Offset(Vector2 value) { }

	public void set_Rotation(float value) { }

	public void set_Tiling(Vector2 value) { }

}

