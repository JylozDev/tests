namespace Models.Models.RegionUserClan;

public class RegionUserClanModel
{
	private readonly IPrimitiveData<Boolean> _isCreating; //Field offset: 0x10
	private readonly IPrimitiveData<ClanJoinTypeDescription> _clanJoinType; //Field offset: 0x18
	private readonly IPrimitiveData<Boolean> _isRequesting; //Field offset: 0x20
	private readonly IPrimitiveData<Boolean> _isLeaving; //Field offset: 0x28
	private readonly IPrimitiveData<ClanLeavingReasonDescription> _leavingReason; //Field offset: 0x30
	private readonly RegionUserClanData _userClan; //Field offset: 0x38
	private readonly IPrimitiveData<Int64> _createClanCooldownTs; //Field offset: 0x40
	private readonly IPrimitiveData<Int64> _joinClanCooldownTs; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IData <ClanData>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <IsClanDataActual>k__BackingField; //Field offset: 0x58

	public bool CanPerformInClanActions
	{
		 get { } //Length: 222
	}

	public bool CanPerformNotInClanActions
	{
		 get { } //Length: 221
	}

	public IData ClanData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long CreateClanCooldownTs
	{
		 get { } //Length: 70
	}

	public bool HasClanId
	{
		 get { } //Length: 86
	}

	public string Id
	{
		 get { } //Length: 79
	}

	public IPrimitiveModel<Boolean> IsClanDataActual
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsCreating
	{
		 get { } //Length: 70
	}

	public bool IsJoining
	{
		 get { } //Length: 170
	}

	public bool IsLeaving
	{
		 get { } //Length: 70
	}

	public bool IsRequesting
	{
		 get { } //Length: 70
		 set { } //Length: 89
	}

	public long JoinClanCooldownTs
	{
		 get { } //Length: 70
	}

	public ClanJoinTypeDescription JoinType
	{
		 get { } //Length: 181
	}

	public ClanLeavingReasonDescription LeavingReason
	{
		 get { } //Length: 181
	}

	public string Name
	{
		 get { } //Length: 79
	}

	public ClanRankDescription Rank
	{
		 get { } //Length: 195
		 set { } //Length: 87
	}

	public string Tag
	{
		 get { } //Length: 79
	}

	public RegionUserClanModel(IPrimitiveData<Boolean> isCreating, IPrimitiveData<ClanJoinTypeDescription> clanJoinType, IPrimitiveData<Boolean> isRequesting, RegionUserClanData userClan, ClanData clan, IPrimitiveData<Boolean> isClanDataActual, IPrimitiveData<Int64> createClanCooldownTs, IPrimitiveData<Int64> joinClanCooldownTs, IPrimitiveData<Boolean> isLeaving, IPrimitiveData<ClanLeavingReasonDescription> leavingReason) { }

	public void CancelCreate() { }

	public void CancelJoin() { }

	public void Clear() { }

	public void FinishCreate() { }

	public void FinishJoin(string name, string tag) { }

	public bool get_CanPerformInClanActions() { }

	public bool get_CanPerformNotInClanActions() { }

	[CompilerGenerated]
	public IData get_ClanData() { }

	public long get_CreateClanCooldownTs() { }

	public bool get_HasClanId() { }

	public string get_Id() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_IsClanDataActual() { }

	public bool get_IsCreating() { }

	public bool get_IsJoining() { }

	public bool get_IsLeaving() { }

	public bool get_IsRequesting() { }

	public long get_JoinClanCooldownTs() { }

	public ClanJoinTypeDescription get_JoinType() { }

	public ClanLeavingReasonDescription get_LeavingReason() { }

	public string get_Name() { }

	public ClanRankDescription get_Rank() { }

	public string get_Tag() { }

	public void LeaveAsLeader(long now) { }

	public void LeaveAsMember(long now) { }

	public void ResetCooldowns() { }

	public void set_IsRequesting(bool value) { }

	public void set_Rank(ClanRankDescription value) { }

	private void SetClanData(string id, string name, string tag) { }

	public void SetLeaving(ClanLeavingReasonDescription reason) { }

	public void StartCreate(string id, string name, string tag) { }

	public void StartJoin(string id, ClanJoinTypeDescription joinType) { }

	private void UnsetClanData() { }

	public void UnsetLeaving() { }

}

