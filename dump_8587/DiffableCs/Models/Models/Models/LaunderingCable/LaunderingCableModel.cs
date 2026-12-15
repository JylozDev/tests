namespace Models.Models.LaunderingCable;

public class LaunderingCableModel
{
	private readonly IPrimitiveData<Boolean> _data; //Field offset: 0x10
	[CompilerGenerated]
	private readonly DescriptionModel<LocationPlotLaunderingCableDescription> <DescriptionModel>k__BackingField; //Field offset: 0x18

	public DescriptionModel<LocationPlotLaunderingCableDescription> DescriptionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsLaunderingCableBroken
	{
		 get { } //Length: 70
	}

	public LaunderingCableModel(IPrimitiveData<Boolean> data) { }

	[CompilerGenerated]
	public DescriptionModel<LocationPlotLaunderingCableDescription> get_DescriptionModel() { }

	public bool get_IsLaunderingCableBroken() { }

	public void SetBroken(bool isBroken) { }

}

