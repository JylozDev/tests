namespace Epic.OnlineServices.Auth;

public sealed class AuthInterface : Handle
{
	public const int ACCOUNTFEATURERESTRICTEDINFO_API_LATEST = 1; //Field offset: 0x0
	public const int ADDNOTIFYLOGINSTATUSCHANGED_API_LATEST = 1; //Field offset: 0x0
	public const int CANCELLOGIN_API_LATEST = 1; //Field offset: 0x0
	public const int COPYIDTOKEN_API_LATEST = 1; //Field offset: 0x0
	public const int COPYUSERAUTHTOKEN_API_LATEST = 1; //Field offset: 0x0
	public const int CREDENTIALS_API_LATEST = 4; //Field offset: 0x0
	public const int DELETEPERSISTENTAUTH_API_LATEST = 2; //Field offset: 0x0
	public const int IDTOKEN_API_LATEST = 1; //Field offset: 0x0
	public const int LINKACCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int LOGIN_API_LATEST = 4; //Field offset: 0x0
	public const int LOGOUT_API_LATEST = 1; //Field offset: 0x0
	public const int PINGRANTINFO_API_LATEST = 2; //Field offset: 0x0
	public const int QUERYIDTOKEN_API_LATEST = 1; //Field offset: 0x0
	public const int TOKEN_API_LATEST = 2; //Field offset: 0x0
	public const int VERIFYIDTOKEN_API_LATEST = 1; //Field offset: 0x0
	public const int VERIFYUSERAUTH_API_LATEST = 1; //Field offset: 0x0

	public AuthInterface() { }

	public AuthInterface(IntPtr innerHandle) { }

	public ulong AddNotifyLoginStatusChanged(ref AddNotifyLoginStatusChangedOptions options, object clientData, OnLoginStatusChangedCallback notification) { }

	public void CancelLogin(ref CancelLoginOptions options, object clientData, OnCancelLoginCallback completionDelegate) { }

	public Result CopyIdToken(ref CopyIdTokenOptions options, out Nullable<IdToken>& outIdToken) { }

	public Result CopyUserAuthToken(ref CopyUserAuthTokenOptions options, EpicAccountId localUserId, out Nullable<Token>& outUserAuthToken) { }

	public void DeletePersistentAuth(ref DeletePersistentAuthOptions options, object clientData, OnDeletePersistentAuthCallback completionDelegate) { }

	public EpicAccountId GetLoggedInAccountByIndex(int index) { }

	public int GetLoggedInAccountsCount() { }

	public LoginStatus GetLoginStatus(EpicAccountId localUserId) { }

	public EpicAccountId GetMergedAccountByIndex(EpicAccountId localUserId, uint index) { }

	public uint GetMergedAccountsCount(EpicAccountId localUserId) { }

	public Result GetSelectedAccountId(EpicAccountId localUserId, out EpicAccountId outSelectedAccountId) { }

	public void LinkAccount(ref LinkAccountOptions options, object clientData, OnLinkAccountCallback completionDelegate) { }

	public void Login(ref LoginOptions options, object clientData, OnLoginCallback completionDelegate) { }

	public void Logout(ref LogoutOptions options, object clientData, OnLogoutCallback completionDelegate) { }

	public void QueryIdToken(ref QueryIdTokenOptions options, object clientData, OnQueryIdTokenCallback completionDelegate) { }

	public void RemoveNotifyLoginStatusChanged(ulong inId) { }

	public void VerifyIdToken(ref VerifyIdTokenOptions options, object clientData, OnVerifyIdTokenCallback completionDelegate) { }

	public void VerifyUserAuth(ref VerifyUserAuthOptions options, object clientData, OnVerifyUserAuthCallback completionDelegate) { }

}

