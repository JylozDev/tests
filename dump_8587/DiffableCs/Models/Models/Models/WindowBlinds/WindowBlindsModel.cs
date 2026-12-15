namespace Models.Models.WindowBlinds;

public class WindowBlindsModel
{
	[CompilerGenerated]
	private readonly WindowBlindsInitializeModel <Initialize>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly WindowBlindsDestroyModel <Destroy>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly OpenCloseRequestModel <OpenCloseRequestModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <AreBlindsOpenModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly DescriptionModel<LocationWindowBlindsDescription> <DescriptionModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly WindowBlindsAffectedCollidersModel <AffectedCollidersModel>k__BackingField; //Field offset: 0x38

	public WindowBlindsAffectedCollidersModel AffectedCollidersModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Boolean> AreBlindsOpenModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DescriptionModel<LocationWindowBlindsDescription> DescriptionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WindowBlindsDestroyModel Destroy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WindowBlindsInitializeModel Initialize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public OpenCloseRequestModel OpenCloseRequestModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WindowBlindsModel(IPrimitiveData<Boolean> areBlindsOpenData) { }

	[CompilerGenerated]
	public WindowBlindsAffectedCollidersModel get_AffectedCollidersModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_AreBlindsOpenModel() { }

	[CompilerGenerated]
	public DescriptionModel<LocationWindowBlindsDescription> get_DescriptionModel() { }

	[CompilerGenerated]
	public WindowBlindsDestroyModel get_Destroy() { }

	[CompilerGenerated]
	public WindowBlindsInitializeModel get_Initialize() { }

	[CompilerGenerated]
	public OpenCloseRequestModel get_OpenCloseRequestModel() { }

}

