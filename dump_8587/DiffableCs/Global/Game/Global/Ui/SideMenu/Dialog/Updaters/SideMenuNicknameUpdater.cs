namespace Game.Global.UI.SideMenu.Dialog.Updaters;

public class SideMenuNicknameUpdater : IUpdater
{
	private readonly GlobalModel _globalModel; //Field offset: 0x10
	private readonly TextLabel<String, String> _nickname; //Field offset: 0x18
	private string _tag; //Field offset: 0x20
	private string _name; //Field offset: 0x28

	public SideMenuNicknameUpdater(GlobalModel globalModel, TextLabel<String, String> nickname) { }

	public override void Update() { }

}

