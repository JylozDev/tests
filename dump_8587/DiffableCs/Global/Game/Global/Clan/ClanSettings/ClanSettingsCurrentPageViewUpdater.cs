namespace Game.Global.Clan.ClanSettings;

public class ClanSettingsCurrentPageViewUpdater : IUpdater
{
	private readonly TextLabel<Int32, Int32> _pageView; //Field offset: 0x10
	private readonly ClanSettingsDialogModel _dialog; //Field offset: 0x18

	public ClanSettingsCurrentPageViewUpdater(TextLabel<Int32, Int32> pageView, ClanSettingsDialogModel dialog) { }

	public override void Update() { }

}

