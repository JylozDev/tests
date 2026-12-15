namespace UnityEngine.UI;

[AddComponentMenu("UI (Canvas)/Effects/Outline", 81)]
[UGUIHelpURL("Outline")]
public class Outline : Shadow
{

	protected Outline() { }

	public virtual void ModifyMesh(VertexHelper vh) { }

}

