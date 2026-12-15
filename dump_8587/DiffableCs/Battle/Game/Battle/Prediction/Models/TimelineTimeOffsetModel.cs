namespace Game.Battle.Prediction.Models;

public class TimelineTimeOffsetModel
{
	public long DrawTs; //Field offset: 0x10
	public TimelineTimeOffsetType TimeOffsetType; //Field offset: 0x18
	public bool IsInstantTransition; //Field offset: 0x1C

	public TimelineTimeOffsetModel() { }

}

