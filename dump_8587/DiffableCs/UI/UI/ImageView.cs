namespace UI;

public class ImageView
{
	[SerializeField]
	private Image _image; //Field offset: 0x10
	private Nullable<Boolean> _enabled; //Field offset: 0x18
	private RectTransform _rectTransform; //Field offset: 0x20

	public bool Enabled
	{
		 get { } //Length: 156
		 set { } //Length: 173
	}

	public RectTransform RectTransform
	{
		 get { } //Length: 219
	}

	public ImageView() { }

	public bool get_Enabled() { }

	public RectTransform get_RectTransform() { }

	public void set_Enabled(bool value) { }

	public void SetColor(Color color) { }

	public void SetMaterial(Material material) { }

	public void SetSprite(Sprite sprite) { }

}

