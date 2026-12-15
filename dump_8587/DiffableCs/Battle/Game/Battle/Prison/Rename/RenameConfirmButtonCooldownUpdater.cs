namespace Game.Battle.Prison.Rename;

public class RenameConfirmButtonCooldownUpdater : IUpdater
{
	private readonly ModalDialogData _modalDialogData; //Field offset: 0x10
	private readonly IPrimitiveModel<Int64> _renameCooldownEndTs; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20

	public RenameConfirmButtonCooldownUpdater(ModalDialogData modalDialogData, IPrimitiveModel<Int64> renameCooldownEndTs, INow now) { }

	public override void Update() { }

}

