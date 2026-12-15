namespace Models.Models.Settlement;

public class SettlementModel
{
	private readonly SettlementCommonPartData _commonPartData; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IReadOnlyDictionary<PlotSlotDescription, PlotSlotModel> <Slots>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int32> <SpotsPresetIndex>k__BackingField; //Field offset: 0x20

	public bool HasOwner
	{
		 get { } //Length: 79
	}

	public bool IsCentralSectorHasOwner
	{
		 get { } //Length: 79
	}

	public bool IsSectorHasOwner
	{
		 get { } //Length: 79
	}

	public IReadOnlyDictionary<PlotSlotDescription, PlotSlotModel> Slots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<Int32> SpotsPresetIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SettlementModel(SettlementData settlementData) { }

	public bool get_HasOwner() { }

	public bool get_IsCentralSectorHasOwner() { }

	public bool get_IsSectorHasOwner() { }

	[CompilerGenerated]
	public IReadOnlyDictionary<PlotSlotDescription, PlotSlotModel> get_Slots() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int32> get_SpotsPresetIndex() { }

	public bool IsSettler(long publicId) { }

}

