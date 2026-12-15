namespace Game.Targets;

public class TargetHintObject
{
	private readonly Transform[] _hintPositions; //Field offset: 0x10
	private readonly Transform _objectTransform; //Field offset: 0x18
	public readonly bool HasHint; //Field offset: 0x20
	[CompilerGenerated]
	private readonly HashSet<Collider> <Colliders>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Transform <PingMarkerPosition>k__BackingField; //Field offset: 0x30

	public HashSet<Collider> Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 ObjectPosition
	{
		 get { } //Length: 59
	}

	public Transform PingMarkerPosition
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TargetHintObject(HashSet<Collider> colliders, Transform objectTransform, Transform[] hintPositions, Transform pingMarkerPosition) { }

	[CompilerGenerated]
	public HashSet<Collider> get_Colliders() { }

	public Vector3 get_ObjectPosition() { }

	[CompilerGenerated]
	public Transform get_PingMarkerPosition() { }

	public Vector3 GetHintPosition(Vector3 position) { }

	public Transform GetHintTransform(Vector3 position) { }

}

