namespace Tripolygon.UModelerX.Runtime;

[DisplayName("FFD 2x2x2")]
[Priority(30)]
[UMPropertyGroup]
[UMXModifier(DocumentUrl = "modeling/ffd-modifier")]
public class FFD2x2x2Modifier : FFDModifier
{

	public virtual int CageSegment
	{
		 get { } //Length: 6
	}

	public FFD2x2x2Modifier() { }

	public virtual int get_CageSegment() { }

}

