namespace Game.Global.Clan.ClanDialog.Updater;

public class EditClanInputActiveUpdater : IUpdater
{
	private readonly TabData<ClanTabs> _tabs; //Field offset: 0x10
	private readonly ClanTabs _activeWithTab; //Field offset: 0x18
	private readonly InputAction _editAction; //Field offset: 0x20
	private bool _isVisible; //Field offset: 0x28

	public EditClanInputActiveUpdater(TabData<ClanTabs> tabs, ClanTabs activeWithTab, InputAction editAction) { }

	private void SetVisible(bool isVisible) { }

	public override void Update() { }

}

