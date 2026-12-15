//Type is in global namespace

[AddComponentMenu("Wwise/AkEnvironment")]
[ExecuteInEditMode]
[RequireComponent(typeof(Collider))]
public class AkEnvironment : MonoBehaviour
{
	internal class AkEnvironment_CompareByPriority : IComparer<AkEnvironment>
	{

		public AkEnvironment_CompareByPriority() { }

		public override int Compare(AkEnvironment a, AkEnvironment b) { }

	}

	internal class AkEnvironment_CompareBySelectionAlgorithm : AkEnvironment_CompareByPriority
	{

		public AkEnvironment_CompareBySelectionAlgorithm() { }

		public virtual int Compare(AkEnvironment a, AkEnvironment b) { }

	}

	public const int MAX_NB_ENVIRONMENTS = 4; //Field offset: 0x0
	public static AkEnvironment_CompareByPriority s_compareByPriority; //Field offset: 0x0
	public static AkEnvironment_CompareBySelectionAlgorithm s_compareBySelectionAlgorithm; //Field offset: 0x8
	public bool excludeOthers; //Field offset: 0x20
	public bool isDefault; //Field offset: 0x21
	public AuxBus data; //Field offset: 0x28
	[CompilerGenerated]
	private Collider <Collider>k__BackingField; //Field offset: 0x30
	public int priority; //Field offset: 0x38
	[FormerlySerializedAs("m_auxBusID")]
	[HideInInspector]
	[SerializeField]
	private int auxBusIdInternal; //Field offset: 0x3C
	[FormerlySerializedAs("valueGuid")]
	[HideInInspector]
	[SerializeField]
	private Byte[] valueGuidInternal; //Field offset: 0x40

	public private Collider Collider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.2 and will be removed in a future release.")]
	public int m_auxBusID
	{
		 get { } //Length: 21
	}

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public Byte[] valueGuid
	{
		 get { } //Length: 173
	}

	private static AkEnvironment() { }

	public AkEnvironment() { }

	public void Awake() { }

	[CompilerGenerated]
	public Collider get_Collider() { }

	public int get_m_auxBusID() { }

	public Byte[] get_valueGuid() { }

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.2 and will be removed in a future release.")]
	public uint GetAuxBusID() { }

	[Obsolete("This functionality is deprecated as of Wwise v2018.1.6 and will be removed in a future release.")]
	public Collider GetCollider() { }

	[CompilerGenerated]
	private void set_Collider(Collider value) { }

}

