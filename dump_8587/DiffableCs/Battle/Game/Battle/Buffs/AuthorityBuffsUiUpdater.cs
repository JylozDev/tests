namespace Game.Battle.Buffs;

public class AuthorityBuffsUiUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<RobberAuthorityLevelDescription, Single> <>9__9_0; //Field offset: 0x8
		public static Func<RobberAuthorityLevelDescription, Single> <>9__9_1; //Field offset: 0x10
		public static Func<RobberAuthorityLevelDescription, Single> <>9__9_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal float <Update>b__9_0(RobberAuthorityLevelDescription desc) { }

		internal float <Update>b__9_1(RobberAuthorityLevelDescription desc) { }

		internal float <Update>b__9_2(RobberAuthorityLevelDescription desc) { }

	}

	private readonly IComponentInstantiateContent<PercentBuffView> _buffTemplate; //Field offset: 0x10
	private readonly ClickableItemsModel<CodexBuffsDescription> _clickableItemsModel; //Field offset: 0x18
	private readonly Transform _buffParent; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly CodexBuffsViewDescriptions _buffsViewDescriptions; //Field offset: 0x30
	private IDisposableContent<PercentBuffView> _sellLootRevenue; //Field offset: 0x38
	private IDisposableContent<PercentBuffView> _cargoExchangeRevenue; //Field offset: 0x40
	private IDisposableContent<PercentBuffView> _fakeLootDropAmount; //Field offset: 0x48

	public AuthorityBuffsUiUpdater(Transform buffParent, IBattleEntitiesModel battleEntitiesModel, CodexBuffsViewDescriptions buffsViewDescriptions, IComponentInstantiateContent<PercentBuffView> buffTemplate, ClickableItemsModel<CodexBuffsDescription> clickableItemsModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__8_0() { }

	private void BonusUpdate(bool hasAuthority, RobberAuthorityLevelDescription level, Func<RobberAuthorityLevelDescription, Single> bonusAmountFunc, CodexBuffsDescription buffDescription, ref IDisposableContent<PercentBuffView>& view) { }

	public override void Update() { }

}

