namespace UnityEngine.Localization.Platform.Android;

public class AdaptiveIcon
{
	[SerializeField]
	private LocalizedTexture m_Background; //Field offset: 0x10
	[SerializeField]
	private LocalizedTexture m_Foreground; //Field offset: 0x18

	public LocalizedTexture Background
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public LocalizedTexture Foreground
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public AdaptiveIcon() { }

	public LocalizedTexture get_Background() { }

	public LocalizedTexture get_Foreground() { }

	public void set_Background(LocalizedTexture value) { }

	public void set_Foreground(LocalizedTexture value) { }

}

