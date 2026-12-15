namespace Game.Global.Checkbox;

public class CheckboxViewSoundUpdater : IUpdater
{
	private readonly ToggleStateView _toggleView; //Field offset: 0x10
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x18
	private bool _value; //Field offset: 0x20

	public CheckboxViewSoundUpdater(ToggleStateView toggleView, GlobalUISoundModel uiSoundModel) { }

	public override void Update() { }

}

