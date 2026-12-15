namespace Game.Battle.Ui;

public class VignetteView : MonoBehaviour
{
	[SerializeField]
	private Image _image; //Field offset: 0x20
	[SerializeField]
	private float _fadeOutSpeed; //Field offset: 0x28
	private float _alpha; //Field offset: 0x2C

	public float Alpha
	{
		 get { } //Length: 6
		 set { } //Length: 191
	}

	public float FadeOutSpeed
	{
		 get { } //Length: 6
	}

	public VignetteView() { }

	public float get_Alpha() { }

	public float get_FadeOutSpeed() { }

	public void set_Alpha(float value) { }

}

