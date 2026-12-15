namespace Game.Global.DeviceScreen;

public class DeviceScreenUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly DeviceScreenModel _deviceScreenModel; //Field offset: 0x18
	private string _resolution; //Field offset: 0x20

	public DeviceScreenUpdater(GlobalModel globalModel) { }

	public override void Update() { }

	private void UpdaterScreen() { }

}

