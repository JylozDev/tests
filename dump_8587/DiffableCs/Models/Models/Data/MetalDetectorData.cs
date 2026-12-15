namespace Models.Data;

public class MetalDetectorData : CompositeData
{
	[CompilerGenerated]
	private readonly LocationMetalDetectorDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsSignal>k__BackingField; //Field offset: 0x28

	public LocationMetalDetectorDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsSignal
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MetalDetectorData(LocationMetalDetectorDescription description) { }

	[CompilerGenerated]
	public LocationMetalDetectorDescription get_Description() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsSignal() { }

}

