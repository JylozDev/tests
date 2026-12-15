namespace Game.ScreenContent;

[DefaultMember("Item")]
public class ScreensContent
{
	private readonly IScreenContentConfig _battle; //Field offset: 0x10
	private readonly IScreenContentConfig _mainMenu; //Field offset: 0x18
	private readonly IScreenContentConfig _realm; //Field offset: 0x20
	private readonly IScreenContentConfig _startGame; //Field offset: 0x28

	public IScreenContentConfig Item
	{
		 get { } //Length: 384
	}

	public ScreensContent(IScreenContentConfig battle, IScreenContentConfig mainMenu, IScreenContentConfig realm, IScreenContentConfig startGame) { }

	public IScreenContentConfig get_Item(ILoadScreen loadScreen) { }

}

