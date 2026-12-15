namespace Models.Models.Knockout;

public class KnockoutModel
{
	private readonly IPrimitiveData<Int64> _endTs; //Field offset: 0x10
	private readonly IPrimitiveData<KnockoutPhaseDescription> _knockoutPhase; //Field offset: 0x18
	private readonly IPrimitiveData<Int32> _knockoutHitDirectionSectorIndex; //Field offset: 0x20
	[CompilerGenerated]
	private int <KillerId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private long <KillerPublicId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private string <KillerNickname>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <KillerClanTag>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private PlayerRoleDescription <KillerRole>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private WeaponDescription <Weapon>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private GrenadeDescription <Grenade>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private KnockoutReasonDescription <Reason>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private PlayerRoleDescription <TargetRole>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private bool <IsSurrendered>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private bool <IsHandcuffing>k__BackingField; //Field offset: 0x71
	[CompilerGenerated]
	private bool <IsHandcuffed>k__BackingField; //Field offset: 0x72
	[CompilerGenerated]
	private readonly IEventsSet<Int32> <Cops>k__BackingField; //Field offset: 0x78
	private int _knockoutHitDirectionSectorIndexCache; //Field offset: 0x80
	private float _knockoutHitDirectionCharacterYawCache; //Field offset: 0x84
	private float _knockoutHitDirectionXCache; //Field offset: 0x88
	private float _knockoutHitDirectionZCache; //Field offset: 0x8C

	public IEventsSet<Int32> Cops
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long EndTs
	{
		 get { } //Length: 70
	}

	public private GrenadeDescription Grenade
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool HasKillerData
	{
		 get { } //Length: 8
	}

	public bool IsDelayAfterRevive
	{
		 get { } //Length: 289
	}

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

	public bool IsKnockedOut
	{
		 get { } //Length: 289
	}

	public private bool IsSurrendered
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 627
	}

	public private string KillerClanTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int KillerId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private string KillerNickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private long KillerPublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public private PlayerRoleDescription KillerRole
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public int KnockoutHitDirectionSectorIndex
	{
		 get { } //Length: 70
	}

	public private KnockoutReasonDescription Reason
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PlayerRoleDescription TargetRole
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private WeaponDescription Weapon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public KnockoutModel(IPrimitiveData<Int64> endTs, IPrimitiveData<KnockoutPhaseDescription> knockoutPhase, IPrimitiveData<Int32> knockoutHitDirectionSectorIndex) { }

	public ValueTuple<Single, Single> CalculateKnockoutHitDirectionForCharacterRotation(float characterYaw) { }

	public void Clear() { }

	[CompilerGenerated]
	public IEventsSet<Int32> get_Cops() { }

	public long get_EndTs() { }

	[CompilerGenerated]
	public GrenadeDescription get_Grenade() { }

	public bool get_HasKillerData() { }

	public bool get_IsDelayAfterRevive() { }

	[CompilerGenerated]
	public bool get_IsHandcuffed() { }

	[CompilerGenerated]
	public bool get_IsHandcuffing() { }

	public bool get_IsKnockedOut() { }

	[CompilerGenerated]
	public bool get_IsSurrendered() { }

	[CompilerGenerated]
	public string get_KillerClanTag() { }

	[CompilerGenerated]
	public int get_KillerId() { }

	[CompilerGenerated]
	public string get_KillerNickname() { }

	[CompilerGenerated]
	public long get_KillerPublicId() { }

	[CompilerGenerated]
	public PlayerRoleDescription get_KillerRole() { }

	public int get_KnockoutHitDirectionSectorIndex() { }

	[CompilerGenerated]
	public KnockoutReasonDescription get_Reason() { }

	[CompilerGenerated]
	public PlayerRoleDescription get_TargetRole() { }

	[CompilerGenerated]
	public WeaponDescription get_Weapon() { }

	public void IncreaseKnockoutDuration(long reviveDuration) { }

	public bool IsMobile(long now) { }

	public void KnockOut(long now) { }

	public void Revive(long now) { }

	public void Set(KnockoutReasonDescription reason, PlayerRoleDescription targetRole, CharacterKnockoutOrDeathRobberStateDescription targetRobberState, int knockoutHitDirectionSectorIndex) { }

	[CompilerGenerated]
	private void set_Grenade(GrenadeDescription value) { }

	[CompilerGenerated]
	private void set_IsHandcuffed(bool value) { }

	[CompilerGenerated]
	private void set_IsHandcuffing(bool value) { }

	[CompilerGenerated]
	private void set_IsSurrendered(bool value) { }

	[CompilerGenerated]
	private void set_KillerClanTag(string value) { }

	[CompilerGenerated]
	private void set_KillerId(int value) { }

	[CompilerGenerated]
	private void set_KillerNickname(string value) { }

	[CompilerGenerated]
	private void set_KillerPublicId(long value) { }

	[CompilerGenerated]
	private void set_KillerRole(PlayerRoleDescription value) { }

	[CompilerGenerated]
	private void set_Reason(KnockoutReasonDescription value) { }

	[CompilerGenerated]
	private void set_TargetRole(PlayerRoleDescription value) { }

	[CompilerGenerated]
	private void set_Weapon(WeaponDescription value) { }

	public void SetKillerData(int id, long publicId, string nickname, string clanTag, PlayerRoleDescription role, WeaponDescription weapon, GrenadeDescription grenade) { }

}

