namespace Game.Global.BattlePass;

public class BattlePassRewardInfo
{
	private readonly BattlePassModel _battlePassModel; //Field offset: 0x10
	private readonly BattlePassAwardsModel _battlePassAwards; //Field offset: 0x18
	private readonly Func<Int32> _getPoints; //Field offset: 0x20
	private readonly Func<CharacterSexDescription> _getSex; //Field offset: 0x28
	private readonly GlobalScreenContent _globalScreenContent; //Field offset: 0x30
	private readonly Dictionary<BattlePassRewardId, Sprite> _icons; //Field offset: 0x38
	private BattlePassDescription _iconsBattlePass; //Field offset: 0x40
	private CharacterSexDescription _iconsSex; //Field offset: 0x48
	private BattlePassDescription _spentBattlePass; //Field offset: 0x50
	private int _spentObtainedCount; //Field offset: 0x58
	private int _spent; //Field offset: 0x5C

	public BattlePassRewardInfo(BattlePassModel battlePassModel, BattlePassAwardsModel battlePassAwards, Func<Int32> getPoints, Func<CharacterSexDescription> getSex, GlobalScreenContent globalScreenContent) { }

	private Sprite FindIcon(BattlePassDescription battlePass, BattlePassRewardId reward, CharacterSexDescription sex) { }

	public int GetAmount(BattlePassDescription battlePass, BattlePassRewardId reward) { }

	private ITooltipContext GetFreeTooltipContext(BattlePassFreeRewardDescription reward) { }

	public Sprite GetIcon(BattlePassDescription battlePass, BattlePassRewardId reward) { }

	public IconFitState GetIconFit(BattlePassDescription battlePass, BattlePassRewardId reward) { }

	public LocalizedString GetName(BattlePassDescription battlePass, BattlePassRewardId reward) { }

	public int GetObtainedVersion(BattlePassDescription battlePass) { }

	public int GetPoints() { }

	private static BattlePassPremiumRewardDescription GetPremiumReward(BattlePassDescription battlePass, BattlePassRewardId reward) { }

	private ITooltipContext GetPremiumTooltipContext(BattlePassPremiumRewardDescription reward) { }

	public int GetPrice(BattlePassDescription battlePass, BattlePassRewardId reward) { }

	private ITooltipContext GetRandomItemTooltipContext(BattlePassRandomItemDescription randomItem) { }

	public RarityItem GetRarity(BattlePassDescription battlePass, BattlePassRewardId reward) { }

	public BattlePassRewardRestriction GetRestriction(BattlePassDescription battlePass, BattlePassRewardId reward, bool canBuyItemRewards) { }

	public CharacterSexDescription GetSex() { }

	public SizeState GetSize(BattlePassDescription battlePass, BattlePassRewardId reward) { }

	public int GetSpent(BattlePassDescription battlePass) { }

	public RewardState GetState(BattlePassDescription battlePass, BattlePassRewardId reward) { }

	public ITooltipContext GetTooltipContext(BattlePassDescription battlePass, BattlePassRewardId reward) { }

	public bool HasPrice(BattlePassRewardId reward) { }

	public bool HasSkin(BattlePassDescription battlePass, BattlePassRewardId reward) { }

	public bool IsAvailable(BattlePassDescription battlePass, BattlePassRewardId reward) { }

	public bool IsLocked(BattlePassDescription battlePass, BattlePassRewardId reward) { }

	public bool IsObtained(BattlePassDescription battlePass, BattlePassRewardId reward) { }

	public bool IsPageUnlocked(BattlePassDescription battlePass, int pageIndex) { }

	public bool TryGetDescription(BattlePassDescription battlePass, BattlePassRewardId reward, out LocalizedString description) { }

}

