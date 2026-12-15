namespace Game.Global.SkinCenter.UI.ViewUpdaters.ShopPacks;

public class SkinCenterPackPreviewPresentationViewUpdater : IUpdater
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterContextsModel _contextsModel; //Field offset: 0x18
	private readonly SkinCenterShopPackPreviewModel _previewModel; //Field offset: 0x20
	private readonly SkinCenterShopPacksView _view; //Field offset: 0x28
	private readonly SkinCenterShopPacksViewDescriptions _viewDescriptions; //Field offset: 0x30
	private readonly IComponentInstantiateContent<SkinCenterPackPreviewItemView> _packPreviewItemContent; //Field offset: 0x38
	private readonly List<IUpdater> _updaters; //Field offset: 0x40
	private readonly List<ISkinCenterItemContext> _presentedContexts; //Field offset: 0x48
	private readonly List<Boolean> _alreadyOwned; //Field offset: 0x50
	private IRegisterDisposable _disposable; //Field offset: 0x58
	private float _shineEndTime; //Field offset: 0x60
	private ShopPackDescription _presentedPack; //Field offset: 0x68
	private CharacterSexDescription _presentedSex; //Field offset: 0x70

	public SkinCenterPackPreviewPresentationViewUpdater(SkinCenterDialogModel dialogModel, SkinCenterShopPacksView view, IComponentInstantiateContent<SkinCenterPackPreviewItemView> packPreviewItemContent, GlobalScreenContent globalScreenContent, IRegisterDisposable registerDisposable) { }

	private void CreatePresentation() { }

	private void DisposePresentation() { }

	private void DisposePresentation(bool keepRevealShine) { }

	private int GetNextRevealIndex(int fromIndex) { }

	private bool KeepRevealShine(int contextsCount) { }

	private bool NeedCreatePresentation() { }

	private void StartRevealShine() { }

	public override void Update() { }

	private void UpdateRevealShine() { }

}

