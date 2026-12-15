namespace Game.Battle.Logs;

public class PlayerLogsUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public static Action<Scope, String> <>9__9_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public static Action<Scope, String> <>9__10_0; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 0})]
		public static Action<Scope, InventoryItemDescription> <>9__11_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <UpdateItemInHands>b__11_0(Scope scope, InventoryItemDescription item) { }

		internal void <UpdateRole>b__10_0(Scope scope, string role) { }

		internal void <UpdateState>b__9_0(Scope scope, string state) { }

	}

	private const string _sentryStateKey = "game.battle.state"; //Field offset: 0x0
	private const string _sentryRoleKey = "game.battle.role"; //Field offset: 0x0
	private const string _sentryItemKey = "game.battle.item"; //Field offset: 0x0
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private Nullable<BattleCharacterState> _state; //Field offset: 0x18
	private PlayerRoleDescription _role; //Field offset: 0x20
	private InventoryItemDescription _item; //Field offset: 0x28

	public PlayerLogsUpdater(IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

	private void UpdateItemInHands(ItemInHandsModel itemInHandsModel) { }

	private void UpdateRole(PlayerRoleDescription role) { }

	private void UpdateState(BattleCharacterState state) { }

}

