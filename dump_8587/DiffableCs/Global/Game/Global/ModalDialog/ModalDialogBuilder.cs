namespace Game.Global.ModalDialog;

public class ModalDialogBuilder
{
	[CompilerGenerated]
	private readonly ModalDialogData <ModalDialogDataModel>k__BackingField; //Field offset: 0x10
	private readonly ModalDialogModel _modalDialogModel; //Field offset: 0x18

	public ModalDialogData ModalDialogDataModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ModalDialogBuilder(ModalDialogModel modalDialogModel) { }

	public ModalDialogBuilder AddCatchyHint(ModalCatchyHintModel component) { }

	public ModalDialogBuilder AddDescription(IText text, ModalAlignment modalAlignment) { }

	public ModalDialogBuilder AddDoubleInfoPanel(ModalDoubleInfoPanelModel component) { }

	public ModalDialogBuilder AddIconInfoPanel(ModalIconInfoPanelModel component) { }

	public ModalDialogBuilder AddInputField(ModalInputFieldModel component) { }

	public ModalDialogBuilder AddLayoutItems(ModalLayoutItemsModel component) { }

	public ModalDialogBuilder AddModalViewDescription(T viewDescription) { }

	public ModalDialogBuilder AddRadioGroup(ModalRadioGroupModel component) { }

	public ModalDialogBuilder AddRealmSystemRequirements(ModalRealmSystemRequirementsModel component) { }

	public ModalDialogBuilder AddRegionSwitchList(RegionSwitchListModel component) { }

	public ModalDialogBuilder AddSlider(SliderModel component) { }

	public ModalDialogBuilder AddTransferCoin(ModalTransferCoinModel component) { }

	public ModalDialogBuilder AddUpdater(IUpdater updater) { }

	public ModalDialogBuilder AddUpdaters(List<IUpdater> updaters) { }

	public ModalDialogBuilder DisableCloseDialogButton() { }

	[CompilerGenerated]
	public ModalDialogData get_ModalDialogDataModel() { }

	public ModalDialogBuilder InvokeCloseClickOnDisposable(IRegisterDisposable parentRegisterDisposable) { }

	public ModalDialogBuilder OpenDialog() { }

	public ModalDialogBuilder SetCancelButton(LocalizedString text, Action cancelAction, InputAction inputAction) { }

	public ModalDialogBuilder SetCheckbox(bool isActive) { }

	public ModalDialogBuilder SetCountdown(long timeLeft, ModalCountdownState state) { }

	public ModalDialogBuilder SetDialogValidator(Func<Boolean> dialogValidator) { }

	public ModalDialogBuilder SetOnCloseClick(Action closeDialogAction) { }

	public ModalDialogBuilder SetOnClosedDialogAction(Action onCloseDialog) { }

	public ModalDialogBuilder SetPlayCloseSound(bool isPlayCloseSound, bool isPlayCloseSoundOnPrimary, bool isPlayCloseSoundOnSecondary) { }

	public ModalDialogBuilder SetPrimaryButton(LocalizedString text, Action onButtonClick, InputAction inputAction, PrimaryButtonMode primaryButtonMode, Func<Boolean> validateButtonClick = null, ConfirmationMode confirmationMode = 0) { }

	public ModalDialogBuilder SetPrimaryButton(LocalizedString text, Action onButtonClick, InputAction inputAction, Func<Boolean> validateButtonClick = null, ConfirmationMode confirmationMode = 0) { }

	public ModalDialogBuilder SetSecondaryButton(LocalizedString text, Action onButtonClick, InputAction inputAction, Func<Boolean> validateButtonClick = null) { }

	public ModalDialogBuilder SetTitle(LocalizedString title) { }

}

