namespace DevToDev.Core.Internal.Services.Implementations;

internal interface IUserService : IReleasable
{

	public event Action OnIdentifiersErased
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Func<Task> OnLevelChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Func<UserEntry, Task> OnUserChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Func<Int64[], Task> OnUserDeleted
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public long ActiveUserDevToDevId
	{
		 get { } //Length: 0
	}

	public string ActiveUserId
	{
		 get { } //Length: 0
	}

	public bool AlwaysNeedBackendIdsRequest
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool HasDevToDevIds
	{
		 get { } //Length: 0
	}

	public bool IsBalanceSent
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsDefaultUser
	{
		 get { } //Length: 0
	}

	public bool IsInitialized
	{
		 get { } //Length: 0
	}

	public bool IsLevelResourcesSuspended
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool IsUserActive
	{
		 get { } //Length: 0
	}

	public bool NeedResetDevToDevIds
	{
		 get { } //Length: 0
	}

	public void ActivateLocation(string name, Nullable<Int32> difficulty, string source) { }

	public Task ActivateUser(string userId) { }

	[CompilerGenerated]
	public void add_OnIdentifiersErased(Action value) { }

	[CompilerGenerated]
	public void add_OnLevelChanged(Func<Task> value) { }

	[CompilerGenerated]
	public void add_OnUserChanged(Func<UserEntry, Task> value) { }

	[CompilerGenerated]
	public void add_OnUserDeleted(Func<Int64[], Task> value) { }

	public void ChangeUserId(string userId, bool dropDefault) { }

	public void ClearLocation(bool writeLog) { }

	public bool Contains(string userId) { }

	public void CreateUser(string userId, bool isDefault) { }

	public void DropBackendIdsForAllUsers() { }

	public long get_ActiveUserDevToDevId() { }

	public string get_ActiveUserId() { }

	public bool get_AlwaysNeedBackendIdsRequest() { }

	public bool get_HasDevToDevIds() { }

	public bool get_IsBalanceSent() { }

	public bool get_IsDefaultUser() { }

	public bool get_IsInitialized() { }

	public bool get_IsLevelResourcesSuspended() { }

	public bool get_IsUserActive() { }

	public bool get_NeedResetDevToDevIds() { }

	public int GetLevelOfUser(long userId) { }

	public LocationEntity GetLocation() { }

	public int GetUserLevel() { }

	public IDictionary<String, Int32> GetUsersData() { }

	public void Initialize() { }

	public bool IsTutorialStepMarked(long step) { }

	public void MarkTutorialStep(long step) { }

	[CompilerGenerated]
	public void remove_OnIdentifiersErased(Action value) { }

	[CompilerGenerated]
	public void remove_OnLevelChanged(Func<Task> value) { }

	[CompilerGenerated]
	public void remove_OnUserChanged(Func<UserEntry, Task> value) { }

	[CompilerGenerated]
	public void remove_OnUserDeleted(Func<Int64[], Task> value) { }

	public Task RemoveInactiveUsers() { }

	public void RemoveUser(string userId) { }

	public void ReplaceUserId(string fromUserId, string toUserId) { }

	public void ResetUserToDefault() { }

	public void set_AlwaysNeedBackendIdsRequest(bool value) { }

	public void set_IsBalanceSent(bool value) { }

	public void set_IsLevelResourcesSuspended(bool value) { }

	public Task SetUserLevel(int level) { }

}

