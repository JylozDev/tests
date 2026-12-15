namespace Models.Data;

public class AccessEntityData : CompositeData
{
	[CompilerGenerated]
	private readonly LocationAccessEntityDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <AccessGrantEndTs>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsAccessGranted>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<Int64> AccessGrantEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationAccessEntityDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsAccessGranted
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AccessEntityData(LocationAccessEntityDescription description) { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_AccessGrantEndTs() { }

	[CompilerGenerated]
	public LocationAccessEntityDescription get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsAccessGranted() { }

}

