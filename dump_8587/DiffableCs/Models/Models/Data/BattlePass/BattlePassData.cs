namespace Models.Data.BattlePass;

public class BattlePassData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsPremiumBought>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsMainRewardClaimed>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly SetData<Int32> <ClaimedPremiumRewards>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly SetData<Int32> <ClaimedFreeRewards>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <ClaimedRepeatableRewardsCount>k__BackingField; //Field offset: 0x40

	public SetData<Int32> ClaimedFreeRewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SetData<Int32> ClaimedPremiumRewards
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> ClaimedRepeatableRewardsCount
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsMainRewardClaimed
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsPremiumBought
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattlePassData(BattlePassDescription battlePass) { }

	[CompilerGenerated]
	public SetData<Int32> get_ClaimedFreeRewards() { }

	[CompilerGenerated]
	public SetData<Int32> get_ClaimedPremiumRewards() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_ClaimedRepeatableRewardsCount() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsMainRewardClaimed() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsPremiumBought() { }

}

