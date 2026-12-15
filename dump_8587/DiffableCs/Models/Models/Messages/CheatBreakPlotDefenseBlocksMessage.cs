namespace Models.Messages;

public class CheatBreakPlotDefenseBlocksMessage : Message
{
	private readonly IPrimitiveData<PlotSlotDescription> _slot; //Field offset: 0x20

	public PlotSlotDescription Slot
	{
		 get { } //Length: 181
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CheatBreakPlotDefenseBlocksMessage(PlotSlotDescription slot) { }

	public CheatBreakPlotDefenseBlocksMessage() { }

	public PlotSlotDescription get_Slot() { }

	public virtual string get_Type() { }

}

