namespace Game.Battle.Buffs;

public class BuffsUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public BuffsUpdater(GlobalModel globalModel, BattleModel battleModel, IBattleUiView uiView, GlobalScreenContent globalScreenContent, IComponentInstantiateContent<PercentBuffView> buffTemplate, BattleScreenContent battleScreenContent, ClickableItemsModel<CodexBuffsDescription> buffsClickableItemsModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

