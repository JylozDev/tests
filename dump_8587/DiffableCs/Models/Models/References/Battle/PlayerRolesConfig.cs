namespace Models.References.Battle;

[BinarySerializable]
public class PlayerRolesConfig
{
	[CompilerGenerated]
	private readonly Func<PlayerRoleDescription> <SettlerFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<PlayerRoleDescription> <CitizenFunc>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Func<PlayerRoleDescription> <RobberFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<PlayerRoleDescription> <CopFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Func<PlayerRoleDescription> <ClanBattleMemberFunc>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Func<PlayerRoleDescription> <PrisonerFunc>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Func<PlayerRoleDescription> <HubberFunc>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, HashSet`1<PlayerRoleDescription>>> <CharacterHitRulesLazy>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, PlayerRoleDescription>> <ChangeRoleRulesLazy>k__BackingField; //Field offset: 0x50

	public IReadOnlyDictionary<PlayerRoleDescription, PlayerRoleDescription> ChangeRoleRules
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, PlayerRoleDescription>> ChangeRoleRulesLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyDictionary<PlayerRoleDescription, HashSet`1<PlayerRoleDescription>> CharacterHitRules
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, HashSet`1<PlayerRoleDescription>>> CharacterHitRulesLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerRoleDescription Citizen
	{
		 get { } //Length: 37
	}

	public Func<PlayerRoleDescription> CitizenFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerRoleDescription ClanBattleMember
	{
		 get { } //Length: 37
	}

	public Func<PlayerRoleDescription> ClanBattleMemberFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerRoleDescription Cop
	{
		 get { } //Length: 37
	}

	public Func<PlayerRoleDescription> CopFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerRoleDescription Hubber
	{
		 get { } //Length: 37
	}

	public Func<PlayerRoleDescription> HubberFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerRoleDescription Prisoner
	{
		 get { } //Length: 37
	}

	public Func<PlayerRoleDescription> PrisonerFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerRoleDescription Robber
	{
		 get { } //Length: 37
	}

	public Func<PlayerRoleDescription> RobberFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerRoleDescription Settler
	{
		 get { } //Length: 37
	}

	public Func<PlayerRoleDescription> SettlerFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlayerRolesConfig(Func<PlayerRoleDescription> settlerFunc, Func<PlayerRoleDescription> citizenFunc, Func<PlayerRoleDescription> robberFunc, Func<PlayerRoleDescription> copFunc, Func<PlayerRoleDescription> clanBattleMemberFunc, Func<PlayerRoleDescription> prisonerFunc, Func<PlayerRoleDescription> hubberFunc, Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, HashSet`1<PlayerRoleDescription>>> characterHitRulesLazy, Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, PlayerRoleDescription>> changeRoleRulesLazy) { }

	public bool CheckHitCharacter(PlayerRoleDescription selfRole, PlayerRoleDescription targetRole) { }

	public IReadOnlyDictionary<PlayerRoleDescription, PlayerRoleDescription> get_ChangeRoleRules() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, PlayerRoleDescription>> get_ChangeRoleRulesLazy() { }

	public IReadOnlyDictionary<PlayerRoleDescription, HashSet`1<PlayerRoleDescription>> get_CharacterHitRules() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, HashSet`1<PlayerRoleDescription>>> get_CharacterHitRulesLazy() { }

	public PlayerRoleDescription get_Citizen() { }

	[CompilerGenerated]
	public Func<PlayerRoleDescription> get_CitizenFunc() { }

	public PlayerRoleDescription get_ClanBattleMember() { }

	[CompilerGenerated]
	public Func<PlayerRoleDescription> get_ClanBattleMemberFunc() { }

	public PlayerRoleDescription get_Cop() { }

	[CompilerGenerated]
	public Func<PlayerRoleDescription> get_CopFunc() { }

	public PlayerRoleDescription get_Hubber() { }

	[CompilerGenerated]
	public Func<PlayerRoleDescription> get_HubberFunc() { }

	public PlayerRoleDescription get_Prisoner() { }

	[CompilerGenerated]
	public Func<PlayerRoleDescription> get_PrisonerFunc() { }

	public PlayerRoleDescription get_Robber() { }

	[CompilerGenerated]
	public Func<PlayerRoleDescription> get_RobberFunc() { }

	public PlayerRoleDescription get_Settler() { }

	[CompilerGenerated]
	public Func<PlayerRoleDescription> get_SettlerFunc() { }

	public bool TryGetNewRole(PlayerRoleDescription oldRole, out PlayerRoleDescription newRole) { }

}

