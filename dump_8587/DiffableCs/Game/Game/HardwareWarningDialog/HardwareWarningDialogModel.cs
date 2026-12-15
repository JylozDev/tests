namespace Game.HardwareWarningDialog;

public class HardwareWarningDialogModel : ScreenModel
{
	[CompilerGenerated]
	private Awaiter<Boolean> <UserAnswerAwaiter>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private HardwareIssue <Issue>k__BackingField; //Field offset: 0x20

	public private HardwareIssue Issue
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Awaiter<Boolean> UserAnswerAwaiter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public HardwareWarningDialogModel() { }

	public void CloseDialog() { }

	[CompilerGenerated]
	public HardwareIssue get_Issue() { }

	[CompilerGenerated]
	public Awaiter<Boolean> get_UserAnswerAwaiter() { }

	public void OpenDialog(HardwareIssue issue) { }

	[CompilerGenerated]
	private void set_Issue(HardwareIssue value) { }

	[CompilerGenerated]
	private void set_UserAnswerAwaiter(Awaiter<Boolean> value) { }

}

