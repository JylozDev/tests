namespace Models.Models.PlotLoot;

public class PlotLootModel
{
	[CompilerGenerated]
	private readonly int <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SetPositionModel <PositionModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <RemoveTsModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <HasCargo>k__BackingField; //Field offset: 0x28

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

	public SetPositionModel PositionModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int64> RemoveTsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PlotLootModel(int id, PlotLootData data) { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_HasCargo() { }

	[CompilerGenerated]
	public int get_Id() { }

	[CompilerGenerated]
	public SetPositionModel get_PositionModel() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_RemoveTsModel() { }

}

