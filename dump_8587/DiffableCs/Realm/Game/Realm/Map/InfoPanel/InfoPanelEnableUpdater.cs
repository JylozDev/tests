namespace Game.Realm.Map.InfoPanel;

public class InfoPanelEnableUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly InfoPanelDialogModel _infoPanelDialogModel; //Field offset: 0x18

	public InfoPanelEnableUpdater(GlobalModel globalModel, InfoPanelDialogModel infoPanelDialogModel) { }

	private bool IsEnabled() { }

	public override void Update() { }

}

