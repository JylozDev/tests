namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks;

public class SkinCenterPackPreviewSelectedItemViewUpdater : IUpdater
{
	private readonly SkinCenterContextsModel _contextsModel; //Field offset: 0x10
	private readonly SkinCenterShopPacksView _view; //Field offset: 0x18
	private ISkinCenterItemContext _selectedContext; //Field offset: 0x20

	public SkinCenterPackPreviewSelectedItemViewUpdater(SkinCenterDialogModel dialogModel, SkinCenterShopPacksView view, IRegisterDisposable registerDisposable) { }

	private void ClearSelectedItem() { }

	private LocalizedString GetDescription(ISkinCenterCellViewDescription cell) { }

	private ISkinCenterItemContext GetSelectedContext() { }

	private void SetSelectedItem(ISkinCenterItemContext context) { }

	public override void Update() { }

}

