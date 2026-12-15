namespace Game.Battle.EntityModel.Roulette;

public class RouletteEntityModel : EntityModel
{
	private readonly IDataTickModel _dataTickModel; //Field offset: 0x18
	[CompilerGenerated]
	private readonly RouletteClientModel <ClientModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly RouletteModel <ServerModel>k__BackingField; //Field offset: 0x28

	public RouletteClientModel ClientModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long LastUpdateTickIndex
	{
		 get { } //Length: 70
	}

	public RouletteModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RouletteEntityModel(int entityId, RouletteModel serverModel, IDataTickModel dataTickModel) { }

	[CompilerGenerated]
	public RouletteClientModel get_ClientModel() { }

	public long get_LastUpdateTickIndex() { }

	[CompilerGenerated]
	public RouletteModel get_ServerModel() { }

}

