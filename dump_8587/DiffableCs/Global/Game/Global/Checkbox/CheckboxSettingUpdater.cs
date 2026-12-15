namespace Game.Global.Checkbox;

public class CheckboxSettingUpdater : IUpdater
{
	private readonly IChangeBufferValue<Boolean> _setting; //Field offset: 0x10
	private readonly ToggleStateView _toggleView; //Field offset: 0x18
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x20
	private bool _value; //Field offset: 0x28

	public CheckboxSettingUpdater(ToggleStateView toggleView, IChangeBufferValue<Boolean> setting, GlobalUISoundModel uiSoundModel) { }

	public override void Update() { }

}

