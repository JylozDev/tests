namespace Utils.LightProbesManager;

public class LightProbeReceiver : MonoBehaviour
{
	private static MaterialPropertyBlock _mpb; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private Transform <OBBCenter>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Если AnchorOverride null то для расчета значения пробы используется центр OrientedBoundingBoxData иначе позиция AnchorOverride.")]
	private Transform <AnchorOverride>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private ISharedMaterialsProvider <SharedMaterialsProvider>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private OrientedBoundingBoxData <OrientedBoundingBoxData>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private LightProbesTwoSidedData <LightProbesTwoSidedData>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private float <RoomIntersectionFactor>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	private int <LightProbesGraphicsBufferId>k__BackingField; //Field offset: 0x88

	public private Transform AnchorOverride
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public int LightProbesGraphicsBufferId
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public private LightProbesTwoSidedData LightProbesTwoSidedData
	{
		[CompilerGenerated]
		 get { } //Length: 28
		[CompilerGenerated]
		private set { } //Length: 25
	}

	public private Transform OBBCenter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private OrientedBoundingBoxData OrientedBoundingBoxData
	{
		[CompilerGenerated]
		 get { } //Length: 29
		[CompilerGenerated]
		private set { } //Length: 26
	}

	public float RoomIntersectionFactor
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 9
	}

	public private ISharedMaterialsProvider SharedMaterialsProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LightProbeReceiver() { }

	public void DrawUsingGizmos(bool selected) { }

	[CompilerGenerated]
	public Transform get_AnchorOverride() { }

	[CompilerGenerated]
	public int get_LightProbesGraphicsBufferId() { }

	[CompilerGenerated]
	public LightProbesTwoSidedData get_LightProbesTwoSidedData() { }

	[CompilerGenerated]
	public Transform get_OBBCenter() { }

	[CompilerGenerated]
	public OrientedBoundingBoxData get_OrientedBoundingBoxData() { }

	[CompilerGenerated]
	public float get_RoomIntersectionFactor() { }

	[CompilerGenerated]
	public ISharedMaterialsProvider get_SharedMaterialsProvider() { }

	public void Initialize(ISharedMaterialsProvider sharedMaterialsProvider, OrientedBoundingBoxData orientedBoundingBoxData, LightProbesTwoSidedData lightProbesTwoSidedData = null) { }

	[CompilerGenerated]
	private void set_AnchorOverride(Transform value) { }

	[CompilerGenerated]
	public void set_LightProbesGraphicsBufferId(int value) { }

	[CompilerGenerated]
	private void set_LightProbesTwoSidedData(LightProbesTwoSidedData value) { }

	[CompilerGenerated]
	private void set_OBBCenter(Transform value) { }

	[CompilerGenerated]
	private void set_OrientedBoundingBoxData(OrientedBoundingBoxData value) { }

	[CompilerGenerated]
	public void set_RoomIntersectionFactor(float value) { }

	[CompilerGenerated]
	private void set_SharedMaterialsProvider(ISharedMaterialsProvider value) { }

	public void SetLightProbesBufferId(int id, LightProbesTwoSidedData lightProbesTwoSidedData = null) { }

	private void SetLightProbesBufferIdMaterial(int id, LightProbesTwoSidedData lightProbesTwoSidedData) { }

	private void SetLightProbesBufferIdMPB(List<Renderer> renderers, int id, LightProbesTwoSidedData lightProbesTwoSidedData) { }

	public void SetLightProbesBufferUsed(bool value) { }

	private void SetLightProbesBufferUsedMaterial(bool value) { }

	private void SetLightProbesBufferUsedMPB(List<Renderer> renderers, bool value) { }

}

