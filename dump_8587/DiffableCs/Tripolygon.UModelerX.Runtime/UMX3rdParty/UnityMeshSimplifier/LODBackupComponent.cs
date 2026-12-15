namespace UMX3rdParty.UnityMeshSimplifier;

[AddComponentMenu(null)]
internal class LODBackupComponent : MonoBehaviour
{
	[SerializeField]
	private Renderer[] originalRenderers; //Field offset: 0x20

	public Renderer[] OriginalRenderers
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public LODBackupComponent() { }

	public Renderer[] get_OriginalRenderers() { }

	public void set_OriginalRenderers(Renderer[] value) { }

}

