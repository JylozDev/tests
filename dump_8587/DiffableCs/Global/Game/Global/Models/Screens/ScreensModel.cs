namespace Game.Global.Models.Screens;

public class ScreensModel
{
	private readonly List<IScreenModel> _stack; //Field offset: 0x10

	public IScreenModel CurrentScreen
	{
		 get { } //Length: 102
	}

	public bool HasOpenedScreen
	{
		 get { } //Length: 64
	}

	public ScreensModel() { }

	public IScreenModel get_CurrentScreen() { }

	public bool get_HasOpenedScreen() { }

	public void Push(IScreenModel model) { }

	public void Remove(IScreenModel model) { }

}

