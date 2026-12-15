namespace Game.Rendering.WaterEffects;

public class WaterEffectsReceiver : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private List<Renderer> <Renderers>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private bool <IsOcean>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Min(0)]
	[SerializeField]
	private float <SizeX>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[Min(0)]
	[SerializeField]
	private float <SizeZ>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private float _topPositionOS; //Field offset: 0x34

	private Vector3 CenterWS
	{
		private get { } //Length: 185
	}

	public private bool IsOcean
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private List<Renderer> Renderers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float SizeX
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float SizeZ
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public float TopPositionWS
	{
		 get { } //Length: 58
	}

	public WaterEffectsReceiver() { }

	private bool CanRegister() { }

	private Vector3 get_CenterWS() { }

	[CompilerGenerated]
	public bool get_IsOcean() { }

	[CompilerGenerated]
	public List<Renderer> get_Renderers() { }

	[CompilerGenerated]
	public float get_SizeX() { }

	[CompilerGenerated]
	public float get_SizeZ() { }

	public float get_TopPositionWS() { }

	private void OnDisable() { }

	private void OnDrawGizmosSelected() { }

	private void OnEnable() { }

	[CompilerGenerated]
	private void set_IsOcean(bool value) { }

	[CompilerGenerated]
	private void set_Renderers(List<Renderer> value) { }

	[CompilerGenerated]
	private void set_SizeX(float value) { }

	[CompilerGenerated]
	private void set_SizeZ(float value) { }

	public float SqrDistance(Vector3 positionWS) { }

}

