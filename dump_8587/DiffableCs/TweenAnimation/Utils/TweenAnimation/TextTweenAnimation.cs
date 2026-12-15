namespace Utils.TweenAnimation;

[RequireComponent(typeof(TextMeshProUGUI))]
public abstract class TextTweenAnimation : FloatTweenAnimation
{
	private TextMeshProUGUI _text; //Field offset: 0x48

	protected TextMeshProUGUI Text
	{
		 get { } //Length: 138
	}

	protected TextTweenAnimation() { }

	protected TextMeshProUGUI get_Text() { }

}

