namespace Models.Models.DamageZone;

public class DamageZoneModel
{
	private readonly DescriptionModel<DamageZoneDescription> _descriptionModel; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CollidersIdData <CollidersIdData>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly DamageZoneInitializeModel <Initialize>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DamageZoneDestroyModel <Destroy>k__BackingField; //Field offset: 0x28

	public CollidersIdData CollidersIdData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DamageZoneDescription Description
	{
		 get { } //Length: 61
	}

	public DamageZoneDestroyModel Destroy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DamageZoneInitializeModel Initialize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsInitialized
	{
		 get { } //Length: 68
	}

	public DamageZoneModel() { }

	[CompilerGenerated]
	public CollidersIdData get_CollidersIdData() { }

	public DamageZoneDescription get_Description() { }

	[CompilerGenerated]
	public DamageZoneDestroyModel get_Destroy() { }

	[CompilerGenerated]
	public DamageZoneInitializeModel get_Initialize() { }

	public bool get_IsInitialized() { }

}

