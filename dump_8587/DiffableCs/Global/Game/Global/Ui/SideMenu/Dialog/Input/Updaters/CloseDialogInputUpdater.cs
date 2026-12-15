namespace Game.Global.UI.SideMenu.Dialog.Input.Updaters;

public class CloseDialogInputUpdater : IUpdater
{
	private readonly PointerButtonView _pointerButtonView; //Field offset: 0x10
	private readonly IScreenModel _dialog; //Field offset: 0x18

	public CloseDialogInputUpdater(PointerButtonView pointerButtonView, IScreenModel dialog) { }

	public override void Update() { }

}

