namespace Game.Global.Clan.ClanSearch;

public class ClanSearchNameFilterControlUpdater : IUpdater
{
	private readonly ClanSearchDialogModel _dialogModel; //Field offset: 0x10
	private readonly ClanSearchDialogView _dialogView; //Field offset: 0x18
	private readonly ModalInputFieldModel _inputFieldModel; //Field offset: 0x20
	private readonly InputFieldView _inputFieldView; //Field offset: 0x28
	private ClanSearchFilter _wasFilter; //Field offset: 0x30
	private readonly ModalInputFieldUpdater _inputFieldUpdater; //Field offset: 0x38

	public ClanSearchNameFilterControlUpdater(ClanSearchDialogModel dialogModel, ClanSearchDialogView dialogView, GlobalScreenContent globalScreenContent, UpdaterPool updaterPool, IRegisterDisposable registerDisposable, ModalInputFieldModel inputFieldModel) { }

	public override void Update() { }

}

