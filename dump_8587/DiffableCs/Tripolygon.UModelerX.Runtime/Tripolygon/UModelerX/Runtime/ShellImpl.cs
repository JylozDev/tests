namespace Tripolygon.UModelerX.Runtime;

public class ShellImpl
{

	public ShellImpl() { }

	private static float CalcEvenThicknessScale(EdMesh edMesh, int vertexID, Vector3 vertexNormal) { }

	internal static void CreateBorderFace(EdMesh outEdMesh, int segments, EdFaceHelper parentFace, Int32[] borderVertex0, Int32[] borderVertex1, Int32[] borderUV0 = null, Int32[] borderUV1 = null) { }

	internal static EdMesh Shell(EdMesh inEdMesh, ShellModifierCache shellCache, bool bTopologyChanged, float outerAmount, float innerAmount, int segments, bool evenThickness = false) { }

}

