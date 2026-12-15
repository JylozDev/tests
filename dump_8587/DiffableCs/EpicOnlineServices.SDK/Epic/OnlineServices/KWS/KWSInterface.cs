namespace Epic.OnlineServices.KWS;

public sealed class KWSInterface : Handle
{
	public const int ADDNOTIFYPERMISSIONSUPDATERECEIVED_API_LATEST = 1; //Field offset: 0x0
	public const int COPYPERMISSIONBYINDEX_API_LATEST = 1; //Field offset: 0x0
	public const int CREATEUSER_API_LATEST = 1; //Field offset: 0x0
	public const int GETPERMISSIONBYKEY_API_LATEST = 1; //Field offset: 0x0
	public const int GETPERMISSIONSCOUNT_API_LATEST = 1; //Field offset: 0x0
	public const int MAX_PERMISSIONS = 16; //Field offset: 0x0
	public const int MAX_PERMISSION_LENGTH = 32; //Field offset: 0x0
	public const int PERMISSIONSTATUS_API_LATEST = 1; //Field offset: 0x0
	public const int QUERYAGEGATE_API_LATEST = 1; //Field offset: 0x0
	public const int QUERYPERMISSIONS_API_LATEST = 1; //Field offset: 0x0
	public const int REQUESTPERMISSIONS_API_LATEST = 1; //Field offset: 0x0
	public const int UPDATEPARENTEMAIL_API_LATEST = 1; //Field offset: 0x0

	public KWSInterface() { }

	public KWSInterface(IntPtr innerHandle) { }

	public ulong AddNotifyPermissionsUpdateReceived(ref AddNotifyPermissionsUpdateReceivedOptions options, object clientData, OnPermissionsUpdateReceivedCallback notificationFn) { }

	public Result CopyPermissionByIndex(ref CopyPermissionByIndexOptions options, out Nullable<PermissionStatus>& outPermission) { }

	public void CreateUser(ref CreateUserOptions options, object clientData, OnCreateUserCallback completionDelegate) { }

	public Result GetPermissionByKey(ref GetPermissionByKeyOptions options, out KWSPermissionStatus outPermission) { }

	public int GetPermissionsCount(ref GetPermissionsCountOptions options) { }

	public void QueryAgeGate(ref QueryAgeGateOptions options, object clientData, OnQueryAgeGateCallback completionDelegate) { }

	public void QueryPermissions(ref QueryPermissionsOptions options, object clientData, OnQueryPermissionsCallback completionDelegate) { }

	public void RemoveNotifyPermissionsUpdateReceived(ulong inId) { }

	public void RequestPermissions(ref RequestPermissionsOptions options, object clientData, OnRequestPermissionsCallback completionDelegate) { }

	public void UpdateParentEmail(ref UpdateParentEmailOptions options, object clientData, OnUpdateParentEmailCallback completionDelegate) { }

}

