namespace Models.Models.RegionUserRealm;

public class RegionUserRealmModel
{
	private const int _emptyRealmId = 999; //Field offset: 0x0
	private readonly IPrimitiveData<Boolean> _isJoining; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _isJoiningRealmSpecified; //Field offset: 0x18
	private readonly IPrimitiveData<LeaveRealmReasonDescription> _leaveReason; //Field offset: 0x20
	private readonly IPrimitiveData<Int32> _realmId; //Field offset: 0x28
	private readonly IPrimitiveData<RealmTypeDescription> _realmType; //Field offset: 0x30
	private readonly RealmNameData _realmName; //Field offset: 0x38
	private readonly IPrimitiveData<Int64> _realmStartTs; //Field offset: 0x40
	private readonly IPrimitiveData<RealmVersion> _realmVersion; //Field offset: 0x48

	public bool CanPerformInRealmActions
	{
		 get { } //Length: 206
	}

	public bool CanPerformNotInRealmActions
	{
		 get { } //Length: 207
	}

	public bool HasRealmId
	{
		 get { } //Length: 82
	}

	public bool IsJoining
	{
		 get { } //Length: 70
	}

	public bool IsJoiningRealmSpecified
	{
		 get { } //Length: 70
	}

	public bool IsLeaving
	{
		 get { } //Length: 77
	}

	public LeaveRealmReasonDescription LeaveReason
	{
		 get { } //Length: 70
	}

	public int RealmId
	{
		 get { } //Length: 70
	}

	public int RealmNameFirstWordIndex
	{
		 get { } //Length: 79
	}

	public int RealmNameSecondWordIndex
	{
		 get { } //Length: 79
	}

	public long RealmStartTs
	{
		 get { } //Length: 70
	}

	public RealmTypeDescription RealmType
	{
		 get { } //Length: 181
	}

	public RealmVersion RealmVersion
	{
		 get { } //Length: 70
	}

	public RegionUserRealmModel(RegionUserCommonPartData commonPart, IPrimitiveData<Boolean> isJoiningRealmSpecified) { }

	public void CancelJoin() { }

	public void CancelLeave() { }

	public void Clear() { }

	public void FinishJoin() { }

	public void FinishLeave() { }

	public bool get_CanPerformInRealmActions() { }

	public bool get_CanPerformNotInRealmActions() { }

	public bool get_HasRealmId() { }

	public bool get_IsJoining() { }

	public bool get_IsJoiningRealmSpecified() { }

	public bool get_IsLeaving() { }

	public LeaveRealmReasonDescription get_LeaveReason() { }

	public int get_RealmId() { }

	public int get_RealmNameFirstWordIndex() { }

	public int get_RealmNameSecondWordIndex() { }

	public long get_RealmStartTs() { }

	public RealmTypeDescription get_RealmType() { }

	public RealmVersion get_RealmVersion() { }

	public void StartJoin(int realmId, RealmTypeDescription realmType, int realmNameFirstWordIndex, int realmNameSecondWordIndex, long realmStartTs, RealmVersion realmVersion, bool isJoiningRealmSpecified) { }

	public void StartLeave(LeaveRealmReasonDescription reason) { }

}

