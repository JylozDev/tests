namespace Tripolygon.UModelerX.Runtime;

[DisplayName("FFD 4x4x4")]
[Priority(50)]
[UMPropertyGroup]
[UMXModifier(DocumentUrl = "modeling/ffd-modifier")]
public class FFD4x4x4Modifier : FFDModifier
{

	public virtual int CageSegment
	{
		 get { } //Length: 6
	}

	public FFD4x4x4Modifier() { }

	public virtual int get_CageSegment() { }

}

