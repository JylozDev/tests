namespace Models.Models.PlotOutbuildingSlot;

public class PlotOutbuildingSlotModel
{
	private readonly IPrimitiveData<OutbuildingDescription> _commonData; //Field offset: 0x10
	private readonly PlotOutbuildingSlotClientData _clientData; //Field offset: 0x18

	public CargoProductionWorkbenchRecipeDescription CargoProductionWorkbenchActiveRecipe
	{
		 get { } //Length: 195
		 set { } //Length: 87
	}

	public OutbuildingDescription Description
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public PlotOutbuildingSlotModel(IPrimitiveData<OutbuildingDescription> commonData, PlotOutbuildingSlotClientData clientData) { }

	public CargoProductionWorkbenchRecipeDescription get_CargoProductionWorkbenchActiveRecipe() { }

	public OutbuildingDescription get_Description() { }

	public void set_CargoProductionWorkbenchActiveRecipe(CargoProductionWorkbenchRecipeDescription value) { }

	public void set_Description(OutbuildingDescription value) { }

}

