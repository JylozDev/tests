namespace Models.Models.PlotSlot;

public class PlotSlotModel : SettlementPlotBaseModel, ISettlementPlotBaseModel
{
	private readonly SettlementPlotCommonPartData _commonPartData; //Field offset: 0x30
	private readonly SettlementPlotClientPartData _clientPartData; //Field offset: 0x38
	[CompilerGenerated]
	private readonly PlotSlotDescription <PlotSlotDescription>k__BackingField; //Field offset: 0x40

	public bool CanSpawn
	{
		 get { } //Length: 153
	}

	public bool HasLockedSpot
	{
		 get { } //Length: 150
	}

	public bool HasOwner
	{
		 get { } //Length: 86
	}

	public bool IsBlockingColliderActive
	{
		 get { } //Length: 79
	}

	public bool IsLocked
	{
		 get { } //Length: 79
	}

	public bool IsPlotUnderConstruction
	{
		 get { } //Length: 79
	}

	public bool IsReservedForMove
	{
		 get { } //Length: 79
	}

	public int LockedSpotIndex
	{
		 get { } //Length: 79
	}

	public string OwnerClanId
	{
		 get { } //Length: 79
	}

	public string OwnerClanName
	{
		 get { } //Length: 79
	}

	public string OwnerClanTag
	{
		 get { } //Length: 79
	}

	public string OwnerNickname
	{
		 get { } //Length: 79
	}

	public long OwnerPublicId
	{
		 get { } //Length: 79
	}

	public PlotSlotDescription PlotSlotDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int SpotIndex
	{
		 get { } //Length: 79
	}

	public PlotSlotModel(PlotSlotDescription plotSlotDescription, PlotSlotData plotSlotData) { }

	public bool get_CanSpawn() { }

	public bool get_HasLockedSpot() { }

	public bool get_HasOwner() { }

	public bool get_IsBlockingColliderActive() { }

	public bool get_IsLocked() { }

	public bool get_IsPlotUnderConstruction() { }

	public bool get_IsReservedForMove() { }

	public int get_LockedSpotIndex() { }

	public string get_OwnerClanId() { }

	public string get_OwnerClanName() { }

	public string get_OwnerClanTag() { }

	public string get_OwnerNickname() { }

	public long get_OwnerPublicId() { }

	[CompilerGenerated]
	public PlotSlotDescription get_PlotSlotDescription() { }

	public int get_SpotIndex() { }

	public bool IsOwner(long publicId) { }

}

