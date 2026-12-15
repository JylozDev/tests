namespace Models.Data;

public class CargoData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<CargoDescription> <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <CumulativePoints>k__BackingField; //Field offset: 0x28

	public IPrimitiveData<Int32> CumulativePoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<CargoDescription> Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CargoData() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_CumulativePoints() { }

	[CompilerGenerated]
	public IPrimitiveData<CargoDescription> get_Description() { }

}

