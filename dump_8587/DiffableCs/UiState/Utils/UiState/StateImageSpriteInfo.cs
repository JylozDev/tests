namespace Utils.UiState;

public class StateImageSpriteInfo : StateInfo<Image>
{
	[SerializeField]
	private Sprite _sprite; //Field offset: 0x18
	[SerializeField]
	private bool _preserveAspect; //Field offset: 0x20
	[SerializeField]
	private bool _fillCenter; //Field offset: 0x21

	public bool FillCenter
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public bool PreserveAspect
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public Sprite Sprite
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public StateImageSpriteInfo() { }

	public virtual void Apply(Image target) { }

	public bool get_FillCenter() { }

	public bool get_PreserveAspect() { }

	public Sprite get_Sprite() { }

	public void set_FillCenter(bool value) { }

	public void set_PreserveAspect(bool value) { }

	public void set_Sprite(Sprite value) { }

	public virtual void Take(Image target) { }

}

