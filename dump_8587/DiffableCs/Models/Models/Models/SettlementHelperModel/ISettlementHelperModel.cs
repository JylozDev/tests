namespace Models.Models.SettlementHelperModel;

public interface ISettlementHelperModel
{

	public bool HaveAccessEntity(int entityId, long publicId) { }

	public bool IsCentralSectorHasOwner() { }

	public bool IsOwnerByEntityId(PlotSlotDescription plotSlotDescription, int characterEntityId) { }

	public bool IsSectorHasOwner() { }

	public bool IsSettlementHasOwner() { }

	public bool IsSettlementOwner(int characterEntityId) { }

	public bool IsSettlementOwner(long publicId) { }

	public bool IsSettlementOwnerOrPlotOwner(int characterEntityId) { }

	public bool IsSettlementOwnerOrPlotOwner(long publicId) { }

	public bool IsSettlementPlotOwner(long publicId) { }

}

