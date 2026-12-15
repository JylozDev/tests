namespace Models.Models.AccessEntity;

public class AccessEntityModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LocationAccessEntityDescription <Description>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPositionModel <InteractPositionModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPositionModel <PositionModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly AccessStateModel <AccessStateModel>k__BackingField; //Field offset: 0x30

	public AccessStateModel AccessStateModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationAccessEntityDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int Id
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public IPositionModel InteractPositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPositionModel PositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AccessEntityModel(AccessEntityData data) { }

	[CompilerGenerated]
	public AccessStateModel get_AccessStateModel() { }

	[CompilerGenerated]
	public LocationAccessEntityDescription get_Description() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public IPositionModel get_InteractPositionModel() { }

	[CompilerGenerated]
	public IPositionModel get_PositionModel() { }

}

