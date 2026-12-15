namespace Game.Battle.Entities.HoldingCell.Models;

public class HoldingCellEntityModel : EntityModel
{
	[CompilerGenerated]
	private readonly HoldingCellModel <ServerModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly HoldingCellClientModel <ClientModel>k__BackingField; //Field offset: 0x20

	public HoldingCellClientModel ClientModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HoldingCellModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HoldingCellEntityModel(int id, HoldingCellModel serverModel) { }

	[CompilerGenerated]
	public HoldingCellClientModel get_ClientModel() { }

	[CompilerGenerated]
	public HoldingCellModel get_ServerModel() { }

}

