namespace Models.Models.CharacterDeath;

public class CharacterDeathModel
{
	private readonly IPrimitiveData<Int64> _ts; //Field offset: 0x10
	private readonly IPrimitiveData<String> _killerName; //Field offset: 0x18
	private readonly IPrimitiveData<Int64> _killerPublicId; //Field offset: 0x20
	private readonly IPrimitiveData<DeathReasonDescription> _reason; //Field offset: 0x28
	private readonly IPrimitiveData<String> _killerClanTag; //Field offset: 0x30
	[CompilerGenerated]
	private PlayerRoleDescription <KillerRole>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <IsSurrendered>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private bool <IsHandcuffing>k__BackingField; //Field offset: 0x41
	[CompilerGenerated]
	private bool <IsHandcuffed>k__BackingField; //Field offset: 0x42

	public private bool IsHandcuffed
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsHandcuffing
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsSurrendered
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public string KillerClanTag
	{
		 get { } //Length: 70
	}

	public string KillerName
	{
		 get { } //Length: 70
	}

	public long KillerPublicId
	{
		 get { } //Length: 70
	}

	public private PlayerRoleDescription KillerRole
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public DeathReasonDescription Reason
	{
		 get { } //Length: 181
	}

	public long Ts
	{
		 get { } //Length: 70
	}

	public CharacterDeathModel(IPrimitiveData<Int64> ts, IPrimitiveData<String> killerName, IPrimitiveData<Int64> killerPublicId, IPrimitiveData<DeathReasonDescription> reason, IPrimitiveData<String> killerClanTag) { }

	public void Clear() { }

	[CompilerGenerated]
	public bool get_IsHandcuffed() { }

	[CompilerGenerated]
	public bool get_IsHandcuffing() { }

	[CompilerGenerated]
	public bool get_IsSurrendered() { }

	public string get_KillerClanTag() { }

	public string get_KillerName() { }

	public long get_KillerPublicId() { }

	[CompilerGenerated]
	public PlayerRoleDescription get_KillerRole() { }

	public DeathReasonDescription get_Reason() { }

	public long get_Ts() { }

	[CompilerGenerated]
	private void set_IsHandcuffed(bool value) { }

	[CompilerGenerated]
	private void set_IsHandcuffing(bool value) { }

	[CompilerGenerated]
	private void set_IsSurrendered(bool value) { }

	[CompilerGenerated]
	private void set_KillerRole(PlayerRoleDescription value) { }

	public void SetDead(long ts, string killerName, string killerClanTag, PlayerRoleDescription killerRole, long killerPublicId, DeathReasonDescription reason, CharacterKnockoutOrDeathRobberStateDescription robberState) { }

}

