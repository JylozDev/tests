namespace Game.Battle.Inputs;

public class KeyboardInputModeUpdater : IUpdater
{
	private readonly KeyboardMouseControlsSettingsModel _controlsSettingsModel; //Field offset: 0x10
	private readonly InputModel _crouch; //Field offset: 0x18
	private readonly InputModel _aim; //Field offset: 0x20
	private readonly InputModel _sprint; //Field offset: 0x28

	public KeyboardInputModeUpdater(KeyboardMouseControlsSettingsModel controlsSettingsModel, InputModel crouch, InputModel aim, InputModel sprint) { }

	public override void Update() { }

}

