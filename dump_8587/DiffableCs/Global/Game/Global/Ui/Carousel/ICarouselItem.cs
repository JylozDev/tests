namespace Game.Global.UI.Carousel;

public interface ICarouselItem
{

	public Sprite Image
	{
		 get { } //Length: 0
	}

	public LocalizedString Title
	{
		 get { } //Length: 0
	}

	public Sprite get_Image() { }

	public LocalizedString get_Title() { }

}

