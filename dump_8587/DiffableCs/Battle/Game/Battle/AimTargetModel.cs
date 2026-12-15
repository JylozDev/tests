namespace Game.Battle;

public class AimTargetModel
{
	internal enum DangerousLevel : int
	{
		Neutral = 0,
		Friendly = 1,
		Dangerous = 2,
	}

	internal enum Type : int
	{
		Undefined = 0,
		VigilantNpc = 1,
		SecurityCamera = 2,
		BattleCharacter = 3,
	}

	[CompilerGenerated]
	private int <CharacterId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Type <TargetType>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private int <OverlayId>k__BackingField; //Field offset: 0x18

	public private int CharacterId
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool HasOverlayTarget
	{
		 get { } //Length: 8
	}

	public bool HasTarget
	{
		 get { } //Length: 17
	}

	public private int OverlayId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Type TargetType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public AimTargetModel() { }

	public void Clear() { }

	[CompilerGenerated]
	public int get_CharacterId() { }

	public bool get_HasOverlayTarget() { }

	public bool get_HasTarget() { }

	[CompilerGenerated]
	public int get_OverlayId() { }

	[CompilerGenerated]
	public Type get_TargetType() { }

	public static DangerousLevel GetDangerousLevelBasedOnRoles(ICharacterSlotsModel characterSlotsModel, ClanBattleTeamsCacheModel clanBattleTeamsCacheModel, PlayerRoleDescription playerRole, BattleCharacterModel aimTargetCharacter, ClanModel clanModel, PartyModel partyModel, RegionUserBattleRoomModel battleRoomModel) { }

	[CompilerGenerated]
	private void set_CharacterId(int value) { }

	[CompilerGenerated]
	private void set_OverlayId(int value) { }

	[CompilerGenerated]
	private void set_TargetType(Type value) { }

	public void SetOverlayTarget(int characterEntityId) { }

	public void SetTarget(int characterEntityId) { }

	public void SetTarget(Type targetType) { }

}

