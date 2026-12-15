namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks;

public class SkinCenterPackPreviewItemViewUpdater : IUpdater
{
	private readonly ISkinCenterItemContext _context; //Field offset: 0x10
	private readonly SkinCenterShopPackPreviewModel _previewModel; //Field offset: 0x18
	private readonly int _index; //Field offset: 0x20
	private readonly bool _alreadyOwned; //Field offset: 0x24
	private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions; //Field offset: 0x28
	private readonly SkinCenterPackPreviewItemView _view; //Field offset: 0x30
	private IDisposableContent<SkinCenterPackPreviewItemView> _content; //Field offset: 0x38
	private Nullable<Boolean> _isIconLoaded; //Field offset: 0x40
	private bool _isOwned; //Field offset: 0x42
	private Nullable<Boolean> _isLocked; //Field offset: 0x43
	private Nullable<Boolean> _isRevealShining; //Field offset: 0x45

	public SkinCenterPackPreviewItemViewUpdater(ISkinCenterItemContext context, SkinCenterShopPackPreviewModel previewModel, int index, bool alreadyOwned, Transform container, float positionX, IComponentInstantiateContent<SkinCenterPackPreviewItemView> itemContentTemplate, SkinCenterShopPacksViewDescriptions viewDescriptions, IRegisterDisposable registerDisposable) { }

	private void Dispose() { }

	private bool IsOwnedRevealed() { }

	private void SetLoadedState(Sprite icon) { }

	private void SetLoadState() { }

	public override void Update() { }

	private void UpdateLoadState() { }

	private void UpdateRevealShine() { }

	private void UpdateState() { }

}

