namespace Models.Models.WaterZone;

public class WaterZoneModel
{
	private readonly DescriptionModel<WaterZoneEntityDescription> _descriptionModel; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CollidersIdData <CollidersIdData>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly WaterZoneInitializeModel <Initialize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly WaterZoneDestroyModel <Destroy>k__BackingField; //Field offset: 0x28

	public CollidersIdData CollidersIdData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WaterZoneDescription Description
	{
		 get { } //Length: 70
	}

	public WaterZoneDestroyModel Destroy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Id
	{
		 get { } //Length: 69
	}

	public WaterZoneInitializeModel Initialize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsInitialized
	{
		 get { } //Length: 68
	}

	public WaterZoneModel() { }

	[CompilerGenerated]
	public CollidersIdData get_CollidersIdData() { }

	public WaterZoneDescription get_Description() { }

	[CompilerGenerated]
	public WaterZoneDestroyModel get_Destroy() { }

	public int get_Id() { }

	[CompilerGenerated]
	public WaterZoneInitializeModel get_Initialize() { }

	public bool get_IsInitialized() { }

}

