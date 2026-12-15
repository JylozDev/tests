namespace Game.Global.Reputation;

public class ReputationViewModel
{
	public readonly Dictionary<ImprisonmentAwardItemDescription, IDisposableContent`1<ReputationRewardView>> ItemsDisposableContent; //Field offset: 0x10
	private ImprisonmentAwardItemDescription _currentAwardItemDescription; //Field offset: 0x18
	[CompilerGenerated]
	private ReputationRewardView <ActiveRewardView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <AwardSetIndex>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <SectionIndex>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private bool <IsScrollToFinalRewardRequested>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <NotificationText>k__BackingField; //Field offset: 0x38

	public private ReputationRewardView ActiveRewardView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int AwardSetIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public ImprisonmentAwardItemDescription CurrentAwardItemDescription
	{
		 get { } //Length: 5
		 set { } //Length: 195
	}

	public bool IsScrollToFinalRewardRequested
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string NotificationText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private int SectionIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public ReputationViewModel() { }

	[CompilerGenerated]
	public ReputationRewardView get_ActiveRewardView() { }

	[CompilerGenerated]
	public int get_AwardSetIndex() { }

	public ImprisonmentAwardItemDescription get_CurrentAwardItemDescription() { }

	[CompilerGenerated]
	public bool get_IsScrollToFinalRewardRequested() { }

	[CompilerGenerated]
	public string get_NotificationText() { }

	[CompilerGenerated]
	public int get_SectionIndex() { }

	[CompilerGenerated]
	private void set_ActiveRewardView(ReputationRewardView value) { }

	[CompilerGenerated]
	private void set_AwardSetIndex(int value) { }

	public void set_CurrentAwardItemDescription(ImprisonmentAwardItemDescription value) { }

	[CompilerGenerated]
	public void set_IsScrollToFinalRewardRequested(bool value) { }

	[CompilerGenerated]
	public void set_NotificationText(string value) { }

	[CompilerGenerated]
	private void set_SectionIndex(int value) { }

}

