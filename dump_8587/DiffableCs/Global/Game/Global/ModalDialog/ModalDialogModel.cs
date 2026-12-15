namespace Game.Global.ModalDialog;

public class ModalDialogModel : ScreenModel
{
	[CompilerGenerated]
	private ModalDialogData <DataModel>k__BackingField; //Field offset: 0x18

	public private ModalDialogData DataModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ModalDialogModel() { }

	public void Clear() { }

	public void CloseDialog() { }

	public void CloseDialogIfOpened(ModalDialogData model) { }

	public ModalDialogBuilder CreateBuilder() { }

	[CompilerGenerated]
	public ModalDialogData get_DataModel() { }

	public bool IsOpened(ModalDialogData model) { }

	public void OpenDialog(ModalDialogData model) { }

	[CompilerGenerated]
	private void set_DataModel(ModalDialogData value) { }

}

