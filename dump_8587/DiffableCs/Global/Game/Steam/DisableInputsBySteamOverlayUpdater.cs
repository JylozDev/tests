namespace Game.Steam;

public class DisableInputsBySteamOverlayUpdater : IUpdater
{
	private readonly ISteamAdapter _steamAdapter; //Field offset: 0x10
	private readonly InputsEnabledModel _inputsEnabledModel; //Field offset: 0x18
	private bool _enabled; //Field offset: 0x20

	public DisableInputsBySteamOverlayUpdater(ISteamAdapter steamAdapter, InputsEnabledModel inputsEnabledModel) { }

	public override void Update() { }

}

