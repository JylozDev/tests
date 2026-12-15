namespace Game.Battle.EntityModel.BankManager;

public class OpenBankAccountDialogUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public GlobalModel globalModel; //Field offset: 0x10
		public InputHandlersManager inputHandlersManager; //Field offset: 0x18
		public IDisposableContent<OpenBankAccountInfoDialogView> content; //Field offset: 0x20
		public OpenBankAccountInfoDialogInputHandler handler; //Field offset: 0x28

		public <>c__DisplayClass1_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x10

	public OpenBankAccountDialogUpdater(BattleModel battleModel, GlobalModel globalModel, IBattleEntitiesModel battleEntitiesModel, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, RectTransform dialogContainer, InputActions inputActions, InputHandlersManager inputHandlersManager, IRoomConnections roomConnections, InteractRaycastModel interactRaycastModel, UpdaterPool updaterPool, RegisterDisposable registerDisposable) { }

	private static VigilantNpcModel GetVigilantNpcModel(IBattleEntitiesModel battleEntitiesModel, int bankManagerEntityId) { }

	private void SetPrice(OpenBankAccountInfoDialogView dialogView, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

