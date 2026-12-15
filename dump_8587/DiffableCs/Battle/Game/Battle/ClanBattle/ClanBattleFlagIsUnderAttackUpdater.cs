namespace Game.Battle.ClanBattle;

public class ClanBattleFlagIsUnderAttackUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, Boolean> <>9__11_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <GetClanBattleFlagState>b__11_0(int _) { }

	}

	private readonly ClanBattleFlagHudView _hud; //Field offset: 0x10
	private readonly ClanBattleModel _clanBattleModel; //Field offset: 0x18
	private readonly LocationDescription _location; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly PhysicsSceneModel _scene; //Field offset: 0x30
	private readonly PhysicsBodiesModel _bodies; //Field offset: 0x38
	private readonly ClientCharacterSlotsModel _slotsModel; //Field offset: 0x40
	private readonly List<PhysicsBodyId> _bodyIds; //Field offset: 0x48
	private readonly ClanBattleTeamsCacheModel _clanBattleTeamsCacheModel; //Field offset: 0x50

	public ClanBattleFlagIsUnderAttackUpdater(ClanBattleFlagHudView hud, BattleModel battleModel, IRegisterDisposable registerDisposable) { }

	private void CheckByCharacter(LocationClanBattleConquestObjectDescription contestedObject, PhysicsBodyId bodyId, ref bool hasAttacker, ref bool hasDefender) { }

	private void CheckByCharactersInVehicle(LocationClanBattleConquestObjectDescription contestedObject, PhysicsBodyId bodyId, ref bool hasAttacker, ref bool hasDefender) { }

	private void Dispose() { }

	private FlagState GetClanBattleFlagState(LocationClanBattleConquestObjectDescription contestedObject) { }

	private bool IsAttacker(BattleCharacterSlotModel slotModel) { }

	private bool IsDefender(BattleCharacterSlotModel slotModel) { }

	public override void Update() { }

}

