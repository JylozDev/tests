namespace Game.Global.Mail.Models;

public class MailDialogModel : ScreenModel
{
	public const int NoSelection = -1; //Field offset: 0x0
	[CompilerGenerated]
	private int <SelectedMailId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private CancellationTokenSource <LoadingSource>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private CancellationTokenSource <UnloadingSource>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <Loaded>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Task <SkinCenterSpritesLoadingTask>k__BackingField; //Field offset: 0x38

	public bool Loaded
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public CancellationTokenSource LoadingSource
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int SelectedMailId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Task SkinCenterSpritesLoadingTask
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CancellationTokenSource UnloadingSource
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public MailDialogModel() { }

	[CompilerGenerated]
	public bool get_Loaded() { }

	[CompilerGenerated]
	public CancellationTokenSource get_LoadingSource() { }

	[CompilerGenerated]
	public int get_SelectedMailId() { }

	[CompilerGenerated]
	public Task get_SkinCenterSpritesLoadingTask() { }

	[CompilerGenerated]
	public CancellationTokenSource get_UnloadingSource() { }

	[CompilerGenerated]
	public void set_Loaded(bool value) { }

	[CompilerGenerated]
	public void set_LoadingSource(CancellationTokenSource value) { }

	[CompilerGenerated]
	public void set_SelectedMailId(int value) { }

	[CompilerGenerated]
	public void set_SkinCenterSpritesLoadingTask(Task value) { }

	[CompilerGenerated]
	public void set_UnloadingSource(CancellationTokenSource value) { }

}

