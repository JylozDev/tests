namespace Game.Global.UI.SideMenu.Dialog.Input.Updaters.Game.Battle.Settings;

public sealed class CopyPlayerUidButtonInputUpdater : IUpdater
{
	private readonly CompositeButtonView _clickButtonView; //Field offset: 0x10
	private readonly GlobalModel _globalModel; //Field offset: 0x18
	private readonly LocalizedString _playerUidCopiedLocalizedString; //Field offset: 0x20

	public CopyPlayerUidButtonInputUpdater(CompositeButtonView clickButtonView, GlobalModel globalModel, LocalizedString playerUidCopiedLocalizedString) { }

	public override void Update() { }

}

