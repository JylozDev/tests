namespace Game.MainMenu.FutureUpdates;

public class FutureUpdatesScrollInputUpdater : IUpdater
{
	private const float _scrollDuration = 0,2; //Field offset: 0x0
	private readonly FutureUpdatesDialogView _view; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private float _scrollFrom; //Field offset: 0x20
	private float _scrollTo; //Field offset: 0x24
	private float _scrollProgress; //Field offset: 0x28

	public FutureUpdatesScrollInputUpdater(FutureUpdatesDialogView view, GlobalUISoundModel uiSoundModel) { }

	private void StartScroll(int direction) { }

	public override void Update() { }

}

