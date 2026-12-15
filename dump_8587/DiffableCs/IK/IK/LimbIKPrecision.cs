namespace IK;

[CreateAssetMenu(fileName = "LimbIKPrecision", menuName = "ScriptableObjects/IK/LimbIKPrecision")]
internal class LimbIKPrecision : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[Header("Iterations count per distance")]
	[Range(0, 10)]
	[SerializeField]
	private int <None>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Range(0, 10)]
	[SerializeField]
	private int <Close>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[Range(0, 10)]
	[SerializeField]
	private int <Medium>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Range(0, 10)]
	[SerializeField]
	private int <Far>k__BackingField; //Field offset: 0x24
	private readonly Dictionary<VisibleDistance, Int32> _iterationsByDistance; //Field offset: 0x28

	public private int Close
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int Far
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int Medium
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int None
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public LimbIKPrecision() { }

	[CompilerGenerated]
	public int get_Close() { }

	[CompilerGenerated]
	public int get_Far() { }

	[CompilerGenerated]
	public int get_Medium() { }

	[CompilerGenerated]
	public int get_None() { }

	public int GetIterationsCount(VisibleDistance distance) { }

	[CompilerGenerated]
	private void set_Close(int value) { }

	[CompilerGenerated]
	private void set_Far(int value) { }

	[CompilerGenerated]
	private void set_Medium(int value) { }

	[CompilerGenerated]
	private void set_None(int value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

