namespace Game.Global.BattlePass;

public class BattlePassRewardsModel
{
	[CompilerGenerated]
	private int <PageIndex>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <PageCount>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private bool <IsScrollJumpRequested>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsScrollToSelectedRequested>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	private BattlePassRewardId <SelectedReward>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private Nullable<BattlePassRewardId> <RequestedReward>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private bool <IsSexSwitchRequested>k__BackingField; //Field offset: 0x30

	public bool IsScrollJumpRequested
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsScrollToSelectedRequested
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsSexSwitchRequested
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int PageCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private int PageIndex
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Nullable<BattlePassRewardId> RequestedReward
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private BattlePassRewardId SelectedReward
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public BattlePassRewardsModel() { }

	[CompilerGenerated]
	public bool get_IsScrollJumpRequested() { }

	[CompilerGenerated]
	public bool get_IsScrollToSelectedRequested() { }

	[CompilerGenerated]
	public bool get_IsSexSwitchRequested() { }

	[CompilerGenerated]
	public int get_PageCount() { }

	[CompilerGenerated]
	public int get_PageIndex() { }

	[CompilerGenerated]
	public Nullable<BattlePassRewardId> get_RequestedReward() { }

	[CompilerGenerated]
	public BattlePassRewardId get_SelectedReward() { }

	public void Open(int pageIndex, BattlePassRewardId reward) { }

	public void Request(BattlePassRewardId reward) { }

	public void ScrollPages(int direction) { }

	public void ScrollToPage(int pageIndex) { }

	public void SelectReward(BattlePassRewardId reward) { }

	[CompilerGenerated]
	public void set_IsScrollJumpRequested(bool value) { }

	[CompilerGenerated]
	public void set_IsScrollToSelectedRequested(bool value) { }

	[CompilerGenerated]
	public void set_IsSexSwitchRequested(bool value) { }

	[CompilerGenerated]
	public void set_PageCount(int value) { }

	[CompilerGenerated]
	private void set_PageIndex(int value) { }

	[CompilerGenerated]
	private void set_RequestedReward(Nullable<BattlePassRewardId> value) { }

	[CompilerGenerated]
	private void set_SelectedReward(BattlePassRewardId value) { }

}

