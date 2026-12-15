namespace System.Data.Common;

public class DataAdapter : Component
{
	private static readonly object s_eventFillError; //Field offset: 0x0
	private MissingMappingAction _missingMappingAction; //Field offset: 0x28

	[DefaultValue(MissingMappingAction::Passthrough (1))]
	public override MissingMappingAction MissingMappingAction
	{
		 get { } //Length: 4
	}

	private static DataAdapter() { }

	public override MissingMappingAction get_MissingMappingAction() { }

}

