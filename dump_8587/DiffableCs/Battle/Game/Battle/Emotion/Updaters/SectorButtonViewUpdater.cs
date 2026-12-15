namespace Game.Battle.Emotion.Updaters;

public class SectorButtonViewUpdater : IUpdater
{
	private enum ButtonState : int
	{
		Normal = 0,
		Hover = 1,
		Pressed = 2,
	}

	private readonly ButtonAnimatorView _view; //Field offset: 0x10
	private readonly SectorInputModel _sectorInputModel; //Field offset: 0x18
	private readonly int _index; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private ButtonState _state; //Field offset: 0x30

	public SectorButtonViewUpdater(ButtonAnimatorView view, SectorInputModel sectorInputModel, int index, IRegisterDisposable registerDisposable, GlobalUISoundModel uiSoundModel) { }

	private ButtonState GetState() { }

	private void SetState(ButtonState state) { }

	public override void Update() { }

}

