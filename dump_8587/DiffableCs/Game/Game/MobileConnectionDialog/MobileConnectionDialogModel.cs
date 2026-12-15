namespace Game.MobileConnectionDialog;

public class MobileConnectionDialogModel : ScreenModel
{
	[CompilerGenerated]
	private Awaiter<Boolean> <UserAnswerAwaiter>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private long <DownloadingSize>k__BackingField; //Field offset: 0x20

	public private long DownloadingSize
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private Awaiter<Boolean> UserAnswerAwaiter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MobileConnectionDialogModel() { }

	public void CloseDialog() { }

	[CompilerGenerated]
	public long get_DownloadingSize() { }

	[CompilerGenerated]
	public Awaiter<Boolean> get_UserAnswerAwaiter() { }

	public void OpenDialog(long downloadingSize) { }

	[CompilerGenerated]
	private void set_DownloadingSize(long value) { }

	[CompilerGenerated]
	private void set_UserAnswerAwaiter(Awaiter<Boolean> value) { }

}

