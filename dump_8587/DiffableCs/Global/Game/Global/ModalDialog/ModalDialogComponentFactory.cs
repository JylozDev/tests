namespace Game.Global.ModalDialog;

public class ModalDialogComponentFactory
{
	private readonly DeviceModel _deviceModel; //Field offset: 0x10
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x18

	public ModalDialogComponentFactory(DeviceModel deviceModel, GlobalScreenContent globalScreenContent) { }

	public IDisposableContent<ModalDescriptionView> GenerateCatchyHintView(RectTransform contentContainer) { }

	public IDisposableContent<ModalDescriptionView> GenerateDescriptionView(RectTransform contentContainer) { }

	public IDisposableContent<ModalDoubleInfoPanelView> GenerateDoubleInfoPanelView(RectTransform contentContainer) { }

	public IDisposableContent<ModalIconInfoPanelView> GenerateIconInfoPanelView(RectTransform contentContainer) { }

	public IDisposableContent<LayoutItemsModalDialogView> GenerateLayoutItemsView(RectTransform contentContainer) { }

	public IDisposableContent<ItemLayoutDialogView> GenerateLayoutItemView(RectTransform itemsContainer) { }

	public IDisposableContent<MinMaxSliderView> GenerateMinMaxSliderView(RectTransform parent) { }

	public IDisposableContent<ModalDialogView> GenerateModalDialog(Transform canvasParent) { }

	public IDisposableContent<CodexPageView> GenerateModalHintsView(RectTransform contentContainer) { }

	public IDisposableContent<ModalRealmSystemRequirementsView> GenerateModalRealmSystemRequirementsView(RectTransform contentContainer) { }

	public IDisposableContent<RadioGroupView> GenerateRadioGroupView(RectTransform contentContainer) { }

	public IDisposableContent<RealmRequirementView> GenerateRealmRequirementView(RectTransform contentContainer) { }

	public IDisposableContent<RegionEntryView> GenerateRegionEntryView(RectTransform contentContainer) { }

	public IDisposableContent<RegionSwitchListView> GenerateRegionSwitchListView(RectTransform contentContainer) { }

	public IDisposableContent<InputFieldWithErrorView> GenerateSearchView(RectTransform contentContainer) { }

	public IDisposableContent<SliderInputFieldView> GenerateSliderInputFieldView(RectTransform contentContainer) { }

	public IDisposableContent<TimeSliderView> GenerateSliderTimeView(RectTransform contentContainer) { }

	public IDisposableContent<SliderView> GenerateSliderView(RectTransform contentContainer) { }

	public IDisposableContent<ModalTransferCoinView> GenerateTransferCoinView(RectTransform contentContainer) { }

}

