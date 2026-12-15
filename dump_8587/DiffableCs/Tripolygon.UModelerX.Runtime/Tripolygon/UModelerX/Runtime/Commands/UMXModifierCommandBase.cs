namespace Tripolygon.UModelerX.Runtime.Commands;

public abstract class UMXModifierCommandBase : UMXModelerCommandBase
{

	[Browsable(False)]
	public UMXModifierCollection Modifiers
	{
		 get { } //Length: 30
	}

	protected UMXModifierCommandBase() { }

	public UMXModifierCollection get_Modifiers() { }

}

