namespace Tripolygon.UModelerX.Runtime;

[DisplayName("FFD 3x3x3")]
[Priority(40)]
[UMPropertyGroup]
[UMXModifier(DocumentUrl = "modeling/ffd-modifier")]
public class FFD3x3x3Modifier : FFDModifier
{

	public virtual int CageSegment
	{
		 get { } //Length: 6
	}

	public FFD3x3x3Modifier() { }

	public virtual int get_CageSegment() { }

}

