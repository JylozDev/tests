namespace Tripolygon.UModelerX.Runtime;

public class TranslateTransformCommand : UMXModelerCommandBase
{
	[SerializeField]
	private bool backup; //Field offset: 0x58
	[SerializeField]
	private Vector3 worldPosition; //Field offset: 0x5C
	[SerializeField]
	private Quaternion localRotation; //Field offset: 0x68
	[SerializeField]
	private Quaternion worldRotation; //Field offset: 0x78
	[SerializeField]
	private Vector3 symmetricWorldPosition; //Field offset: 0x88
	[SerializeField]
	private Quaternion symmetricLocalRotation; //Field offset: 0x94
	[SerializeField]
	private Quaternion symmetricWorldRotation; //Field offset: 0xA4
	[SerializeField]
	private Vector3 localScale; //Field offset: 0xB4
	[SerializeField]
	private Vector3 lossyScale; //Field offset: 0xC0
	[SerializeField]
	private Matrix4x4 modelerLocalToWorld; //Field offset: 0xCC
	[CompilerGenerated]
	[SerializeField]
	private Transform <Transform>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	[SerializeField]
	private Transform <SymmetryTransform>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <Pos>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	[SerializeField]
	private Quaternion <Rot>k__BackingField; //Field offset: 0x12C
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <Scale>k__BackingField; //Field offset: 0x13C

	public virtual UMXCommandModificationType ModificationType
	{
		 get { } //Length: 3
	}

	public Vector3 Pos
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 22
	}

	public Quaternion Rot
	{
		[CompilerGenerated]
		 get { } //Length: 14
		[CompilerGenerated]
		 set { } //Length: 11
	}

	public Vector3 Scale
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		 set { } //Length: 22
	}

	public Transform SymmetryTransform
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Transform Transform
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public TranslateTransformCommand(Transform inTransform, Transform inSymmetryTransform) { }

	public TranslateTransformCommand() { }

	public virtual UMXCommandModificationType get_ModificationType() { }

	[CompilerGenerated]
	public Vector3 get_Pos() { }

	[CompilerGenerated]
	public Quaternion get_Rot() { }

	[CompilerGenerated]
	public Vector3 get_Scale() { }

	[CompilerGenerated]
	public Transform get_SymmetryTransform() { }

	[CompilerGenerated]
	public Transform get_Transform() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	[CompilerGenerated]
	public void set_Pos(Vector3 value) { }

	[CompilerGenerated]
	public void set_Rot(Quaternion value) { }

	[CompilerGenerated]
	public void set_Scale(Vector3 value) { }

	[CompilerGenerated]
	public void set_SymmetryTransform(Transform value) { }

	[CompilerGenerated]
	public void set_Transform(Transform value) { }

	public void Translate(Vector3 pos, Quaternion rot) { }

	public void TranslateDelta(Vector3 pos, Quaternion rot, Vector3 scale) { }

	internal void UpdateTranslate() { }

}

