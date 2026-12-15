namespace Game.Battle.Entities.WindowBlinds;

public class WindowBlindsAnimationAndSoundViewUpdater : IUpdater
{
	private readonly WindowBlindsModel _server; //Field offset: 0x10
	private readonly WindowBlindsView _view; //Field offset: 0x18
	private bool _wasOpen; //Field offset: 0x20

	public WindowBlindsAnimationAndSoundViewUpdater(WindowBlindsEntityModel windowBlindsEntityModel, WindowBlindsView view) { }

	private void CloseInstantly() { }

	private void OpenInstantly() { }

	public override void Update() { }

}

