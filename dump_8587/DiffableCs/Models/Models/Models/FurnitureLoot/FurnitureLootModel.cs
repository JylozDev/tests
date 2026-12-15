namespace Models.Models.FurnitureLoot;

public class FurnitureLootModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SetPositionModel <PositionModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPositionModel <InteractPositionModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <SpawnTickIndex>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HasCargo>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <OwnerPublicId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <LootChanged>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveModel<FurnitureTypeDescription> <FurnitureType>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveModel<IIdentified> <FurnitureId>k__BackingField; //Field offset: 0x50

	public IPrimitiveModel<IIdentified> FurnitureId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<FurnitureTypeDescription> FurnitureType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Boolean> HasCargo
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

	public bool LootChanged
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public IPrimitiveModel<Int64> OwnerPublicId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SetPositionModel PositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int32> SpawnTickIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public FurnitureLootModel(int id, FurnitureLootData data) { }

	[CompilerGenerated]
	public IPrimitiveModel<IIdentified> get_FurnitureId() { }

	[CompilerGenerated]
	public IPrimitiveModel<FurnitureTypeDescription> get_FurnitureType() { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_HasCargo() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public IPositionModel get_InteractPositionModel() { }

	[CompilerGenerated]
	public bool get_LootChanged() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_OwnerPublicId() { }

	[CompilerGenerated]
	public SetPositionModel get_PositionModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_SpawnTickIndex() { }

	[CompilerGenerated]
	public void set_LootChanged(bool value) { }

}

