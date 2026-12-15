namespace UnityEngine.Rendering;

[AddComponentMenu("Miscellaneous/Volume")]
[ExecuteAlways]
public class Volume : MonoBehaviour, IVolume
{
	[FormerlySerializedAs("isGlobal")]
	[SerializeField]
	private bool m_IsGlobal; //Field offset: 0x20
	[Delayed]
	[FormerlySerializedAs("m_Priority")]
	public float priority; //Field offset: 0x24
	[FormerlySerializedAs("m_BlendDistance")]
	public float blendDistance; //Field offset: 0x28
	[FormerlySerializedAs("m_Weight")]
	[Range(0, 1)]
	public float weight; //Field offset: 0x2C
	public VolumeProfile sharedProfile; //Field offset: 0x30
	private readonly List<Collider> m_Colliders; //Field offset: 0x38
	private GameObject m_CachedGameObject; //Field offset: 0x40
	private int m_PreviousLayer; //Field offset: 0x48
	private float m_PreviousPriority; //Field offset: 0x4C
	private VolumeProfile m_InternalProfile; //Field offset: 0x50

	internal GameObject cachedGameObject
	{
		internal get { } //Length: 5
	}

	public override List<Collider> colliders
	{
		 get { } //Length: 5
	}

	public override bool isGlobal
	{
		 get { } //Length: 5
		 set { } //Length: 3150
	}

	public VolumeProfile profile
	{
		 get { } //Length: 702
		 set { } //Length: 13
	}

	internal VolumeProfile profileRef
	{
		internal get { } //Length: 113
	}

	public Volume() { }

	internal GameObject get_cachedGameObject() { }

	public override List<Collider> get_colliders() { }

	public override bool get_isGlobal() { }

	public VolumeProfile get_profile() { }

	internal VolumeProfile get_profileRef() { }

	public bool HasInstantiatedProfile() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValidate() { }

	public override void set_isGlobal(bool value) { }

	public void set_profile(VolumeProfile value) { }

	private void Update() { }

	public void UpdateColliders() { }

	internal void UpdateLayer() { }

	internal void UpdatePriority() { }

}

