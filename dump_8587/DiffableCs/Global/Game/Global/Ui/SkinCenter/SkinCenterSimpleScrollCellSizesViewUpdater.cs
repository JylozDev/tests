namespace Game.Global.UI.SkinCenter;

public class SkinCenterSimpleScrollCellSizesViewUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterDialogView _view; //Field offset: 0x18
	private readonly WeaponBaseViewDescriptions _weaponBaseViewDescriptions; //Field offset: 0x20
	private readonly SkinCenterCellSizesViewDescription _cellSizesViewDescription; //Field offset: 0x28
	private SkinCenterTab _lastTab; //Field offset: 0x30

	public SkinCenterSimpleScrollCellSizesViewUpdater(SkinCenterDialogModel dialogModel, SkinCenterDialogView view, WeaponBaseViewDescriptions weaponBaseViewDescriptions, SkinCenterCellSizesViewDescription cellSizesViewDescription) { }

	public override void Update() { }

}

