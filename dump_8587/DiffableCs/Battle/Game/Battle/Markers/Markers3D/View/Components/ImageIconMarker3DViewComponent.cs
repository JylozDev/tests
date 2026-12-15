namespace Game.Battle.Markers.Markers3D.View.Components;

public class ImageIconMarker3DViewComponent : MarkerIconView
{
	[SerializeField]
	private GraphicsPalette _palette; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Image <Image>k__BackingField; //Field offset: 0x28

	public private Image Image
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ImageIconMarker3DViewComponent() { }

	[CompilerGenerated]
	public Image get_Image() { }

	[CompilerGenerated]
	private void set_Image(Image value) { }

	public virtual void SetColor(Color value) { }

	public virtual void SetIcon(Sprite value, PaletteColor color) { }

	public virtual void SetIcon(Sprite value) { }

}

