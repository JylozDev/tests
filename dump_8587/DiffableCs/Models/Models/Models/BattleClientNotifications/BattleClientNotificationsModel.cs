namespace Models.Models.BattleClientNotifications;

public class BattleClientNotificationsModel
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public RouletteModel rouletteModel; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		internal bool <RouletteBigWin>b__0(BattleCharacterModel model) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public RouletteModel rouletteModel; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		internal bool <RouletteWinningNumber>b__0(BattleCharacterModel model) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		public RouletteModel rouletteModel; //Field offset: 0x10

		public <>c__DisplayClass28_0() { }

		internal bool <RouletteRoundResult>b__0(BattleCharacterModel model) { }

	}

	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x10
	private readonly Dictionary<Int32, CarModel> _cars; //Field offset: 0x18
	private readonly IParties _parties; //Field offset: 0x20
	private readonly OccupiedCharacterSlotsModel _occupiedCharacterSlotsModel; //Field offset: 0x28
	private readonly LocationDescription _location; //Field offset: 0x30

	private PlayerRoleDescription Cop
	{
		private get { } //Length: 82
	}

	private PlayerRoleDescription Robber
	{
		private get { } //Length: 82
	}

	public BattleClientNotificationsModel(Dictionary<Int32, BattleCharacterModel> battleCharacters, Dictionary<Int32, CarModel> cars, IParties parties, OccupiedCharacterSlotsModel occupiedCharacterSlotsModel, LocationDescription location) { }

	[CompilerGenerated]
	private bool <CharacterArrested>b__23_0(BattleCharacterModel model) { }

	[CompilerGenerated]
	private bool <CharacterHandcuffed>b__22_0(BattleCharacterModel model) { }

	[CompilerGenerated]
	private bool <CharacterKnockedOut>b__19_0(BattleCharacterModel model) { }

	[CompilerGenerated]
	private bool <CharacterKnockoutFinish>b__20_0(BattleCharacterModel model) { }

	[CompilerGenerated]
	private bool <CharacterMurdered>b__21_0(BattleCharacterModel model) { }

	public void CharacterArrested(int targetEntityId, bool targetIsDangerous, int actorEntityId, string actorName, string actorClanTag) { }

	public void CharacterHandcuffed(int targetEntityId, bool targetIsDangerous, int actorEntityId, string actorName, string actorClanTag) { }

	public void CharacterKnockedOut(int targetEntityId, bool targetIsDangerous, PlayerRoleDescription targetRole, int actorEntityId, bool actorIsDangerous, string actorName, string actorClanTag, PlayerRoleDescription actorRole, WeaponDescription weapon, GrenadeDescription grenade) { }

	public void CharacterKnockoutFinish(int targetEntityId, bool targetIsDangerous, PlayerRoleDescription targetRole, int actorEntityId, bool actorIsDangerous, string actorName, string actorClanTag, PlayerRoleDescription actorRole, WeaponDescription weapon, GrenadeDescription grenade) { }

	public void CharacterMurdered(int targetEntityId, bool targetIsDangerous, PlayerRoleDescription targetRole, int actorEntityId, bool actorIsDangerous, string actorName, string actorClanTag, PlayerRoleDescription actorRole, WeaponDescription weapon, GrenadeDescription grenade) { }

	private KillLog CreateKillLogNotification(KillLogReasonDescription reason, int targetEntityId, bool targetIsDangerous, PlayerRoleDescription targetRole, int actorEntityId, bool actorIsDangerous, string actorName, string actorClanTag, PlayerRoleDescription actorRole, WeaponDescription weapon = null, GrenadeDescription grenade = null) { }

	private KillLog CreateNotification(KillLogReasonDescription reason, long targetPublicId, bool targetIsDangerous, string targetName, string targetClanTag, PlayerRoleDescription targetRole, long actorPublicId = 0, bool actorIsDangerous = false, string actorName = null, string actorClanTag = null, PlayerRoleDescription actorRole = null, WeaponDescription weapon = null, GrenadeDescription grenade = null) { }

	public void CriminalFled(long publicId, string name, string clanTag) { }

	public void CriminalNeutralized(long publicId, string name, string clanTag) { }

	public void CriminalNeutralizeReward(int robberEntityId, long publicId, string name, string clanTag) { }

	private PlayerRoleDescription get_Cop() { }

	private PlayerRoleDescription get_Robber() { }

	public void GrandHeist(GrandHeistDescription grandHeist) { }

	public void LocationPlotAlarm(long ownerPublicId, string ownerName) { }

	public void NewRealmCreated(int realmId, RealmTypeDescription realmType, int firstWordIndex, int secondWordIndex, long startTs, RealmVersion realmVersion) { }

	private void Notify(BattleCharacterModel battleCharacterModel, ClientNotification notification) { }

	private void NotifyAll(ClientNotification notification, Func<BattleCharacterModel, Boolean> predicate) { }

	public void NotifyAll(ClientNotification notification) { }

	public void RobberArrested(long publicId, string robberName, string robberClanTag, bool isWanted) { }

	public void RouletteBigWin(RouletteModel rouletteModel, long publicId, string ownerName, string clanTag, int reward) { }

	public void RouletteRoundResult(RouletteModel rouletteModel, IReadOnlyCollection<ValueTuple`2<Int32, Int32>> winners) { }

	public void RouletteWinningNumber(RouletteModel rouletteModel) { }

	public void TakeConquestItemsCashReward(string clanName) { }

	public void TakeSettlementTax(long publicId, string ownerName, string ownerClanTag) { }

	private bool TryGetPlayerInfo(int entityId, out long publicId, out string nickname, out string clanTag) { }

	private bool TryGetPublicId(int entityId, out long publicId) { }

}

