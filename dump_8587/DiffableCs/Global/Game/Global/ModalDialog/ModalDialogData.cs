namespace Game.Global.ModalDialog;

public class ModalDialogData
{
	public LocalizedString Title; //Field offset: 0x10
	public ButtonModel PrimaryButton; //Field offset: 0x18
	public ButtonModel SecondaryButton; //Field offset: 0x20
	public long PrimaryButtonCooldownTimeLeft; //Field offset: 0x28
	public ModalCheckboxModel ModalCheckboxModel; //Field offset: 0x30
	public ModalCountdownModel ModalCountdownModel; //Field offset: 0x38
	public readonly List<ModalComponentModel> ModalComponentModels; //Field offset: 0x40
	public List<IUpdater> AdditionalUpdaters; //Field offset: 0x48
	public Func<Boolean> DialogValidation; //Field offset: 0x50
	public Action OnCloseClick; //Field offset: 0x58
	public Action OnClosedAction; //Field offset: 0x60
	public bool HasCloseDialogButton; //Field offset: 0x68
	public bool IsPlayCloseSound; //Field offset: 0x69
	public bool IsPlayCloseSoundOnPrimaryButton; //Field offset: 0x6A
	public bool IsPlayCloseSoundOnSecondaryButton; //Field offset: 0x6B

	public ModalDialogData() { }

}

