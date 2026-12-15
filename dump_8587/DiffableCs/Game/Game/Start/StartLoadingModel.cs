namespace Game.Start;

public class StartLoadingModel
{
	private bool _isEnd; //Field offset: 0x10
	[CompilerGenerated]
	private GameStartStep <Step>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private bool <ShowDownloading>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private float <Progress>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private string <DownloadingText>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private long <TotalLoadingBytes>k__BackingField; //Field offset: 0x28

	public string DownloadingText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool IsVisible
	{
		 get { } //Length: 8
	}

	public float Progress
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public bool ShowDownloading
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public GameStartStep Step
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public long TotalLoadingBytes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public StartLoadingModel() { }

	public void End() { }

	[CompilerGenerated]
	public string get_DownloadingText() { }

	public bool get_IsVisible() { }

	[CompilerGenerated]
	public float get_Progress() { }

	[CompilerGenerated]
	public bool get_ShowDownloading() { }

	[CompilerGenerated]
	public GameStartStep get_Step() { }

	[CompilerGenerated]
	public long get_TotalLoadingBytes() { }

	[CompilerGenerated]
	public void set_DownloadingText(string value) { }

	[CompilerGenerated]
	public void set_Progress(float value) { }

	[CompilerGenerated]
	public void set_ShowDownloading(bool value) { }

	[CompilerGenerated]
	public void set_Step(GameStartStep value) { }

	[CompilerGenerated]
	public void set_TotalLoadingBytes(long value) { }

}

