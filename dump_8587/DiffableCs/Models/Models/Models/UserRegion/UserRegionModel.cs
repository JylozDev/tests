namespace Models.Models.UserRegion;

public class UserRegionModel
{
	private readonly IPrimitiveData<Boolean> _isJoining; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _isLeaving; //Field offset: 0x18
	private readonly IPrimitiveData<Boolean> _isDataInRegion; //Field offset: 0x20
	private readonly IPrimitiveData<RegionClusterDescription> _region; //Field offset: 0x28
	private readonly IPrimitiveData<Int64> _leaveRegionCooldownTs; //Field offset: 0x30
	private readonly IPrimitiveData<Int64> _connectRegionCooldownEndTs; //Field offset: 0x38
	[CompilerGenerated]
	private readonly RegionConnectionModel <RegionConnectionModel>k__BackingField; //Field offset: 0x40

	public bool CanPerformInRegionActions
	{
		 get { } //Length: 44
	}

	public bool CanPerformNotInRegionActions
	{
		 get { } //Length: 46
	}

	public long ConnectRegionCooldownEndTs
	{
		 get { } //Length: 70
	}

	private bool HasRegion
	{
		private get { } //Length: 176
	}

	public bool IsDataInRegion
	{
		 get { } //Length: 70
	}

	public bool IsInProcess
	{
		 get { } //Length: 133
	}

	public bool IsInRegion
	{
		 get { } //Length: 90
	}

	public bool IsJoining
	{
		 get { } //Length: 70
	}

	public bool IsLeaving
	{
		 get { } //Length: 70
	}

	public long LeaveRegionCooldownTs
	{
		 get { } //Length: 70
		 set { } //Length: 88
	}

	public RegionClusterDescription Region
	{
		 get { } //Length: 181
	}

	public RegionConnectionModel RegionConnectionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UserRegionModel(UserCommonPartData commonPart, UserClientPartData clientPart, IPrimitiveData<Boolean> isDataInRegion) { }

	public void FinishJoin() { }

	public void FinishLeave() { }

	public bool get_CanPerformInRegionActions() { }

	public bool get_CanPerformNotInRegionActions() { }

	public long get_ConnectRegionCooldownEndTs() { }

	private bool get_HasRegion() { }

	public bool get_IsDataInRegion() { }

	public bool get_IsInProcess() { }

	public bool get_IsInRegion() { }

	public bool get_IsJoining() { }

	public bool get_IsLeaving() { }

	public long get_LeaveRegionCooldownTs() { }

	public RegionClusterDescription get_Region() { }

	[CompilerGenerated]
	public RegionConnectionModel get_RegionConnectionModel() { }

	public void set_LeaveRegionCooldownTs(long value) { }

	public void SetDataReturned() { }

	public void StartJoin(RegionClusterDescription cluster) { }

	public void StartLeave() { }

	public void StopLeave() { }

}

