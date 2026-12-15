namespace UnityEngine.Animations;

[NativeHeader("Modules/Animation/Constraints/ParentConstraint.h")]
[NativeHeader("Modules/Animation/Constraints/Constraint.bindings.h")]
[RequireComponent(typeof(Transform))]
[UsedByNativeCode]
public sealed class ParentConstraint : Behaviour, IConstraint, IConstraintInternal
{

	public override bool constraintActive
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public override bool locked
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	public Vector3 rotationAtRest
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public Axis rotationAxis
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public Vector3[] rotationOffsets
	{
		 get { } //Length: 298
		 set { } //Length: 260
	}

	public override int sourceCount
	{
		 get { } //Length: 155
	}

	public Vector3 translationAtRest
	{
		 get { } //Length: 144
		 set { } //Length: 133
	}

	public Axis translationAxis
	{
		 get { } //Length: 118
		 set { } //Length: 131
	}

	public Vector3[] translationOffsets
	{
		 get { } //Length: 298
		 set { } //Length: 260
	}

	public override float weight
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	private ParentConstraint() { }

	public override int AddSource(ConstraintSource source) { }

	private static int AddSource_Injected(IntPtr _unity_self, in ConstraintSource source) { }

	public override bool get_constraintActive() { }

	private static bool get_constraintActive_Injected(IntPtr _unity_self) { }

	public override bool get_locked() { }

	private static bool get_locked_Injected(IntPtr _unity_self) { }

	public Vector3 get_rotationAtRest() { }

	private static void get_rotationAtRest_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public Axis get_rotationAxis() { }

	private static Axis get_rotationAxis_Injected(IntPtr _unity_self) { }

	public Vector3[] get_rotationOffsets() { }

	private static void get_rotationOffsets_Injected(IntPtr _unity_self, out BlittableArrayWrapper ret) { }

	public override int get_sourceCount() { }

	public Vector3 get_translationAtRest() { }

	private static void get_translationAtRest_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public Axis get_translationAxis() { }

	private static Axis get_translationAxis_Injected(IntPtr _unity_self) { }

	public Vector3[] get_translationOffsets() { }

	private static void get_translationOffsets_Injected(IntPtr _unity_self, out BlittableArrayWrapper ret) { }

	public override float get_weight() { }

	private static float get_weight_Injected(IntPtr _unity_self) { }

	public Vector3 GetRotationOffset(int index) { }

	[NativeName("GetRotationOffset")]
	private Vector3 GetRotationOffsetInternal(int index) { }

	private static void GetRotationOffsetInternal_Injected(IntPtr _unity_self, int index, out Vector3 ret) { }

	public override ConstraintSource GetSource(int index) { }

	[FreeFunction("ConstraintBindings::GetSourceCount")]
	private static int GetSourceCountInternal(ParentConstraint self) { }

	private static int GetSourceCountInternal_Injected(IntPtr self) { }

	[NativeName("GetSource")]
	private ConstraintSource GetSourceInternal(int index) { }

	private static void GetSourceInternal_Injected(IntPtr _unity_self, int index, out ConstraintSource ret) { }

	[FreeFunction(Name = "ConstraintBindings::GetSources", HasExplicitThis = True)]
	public override void GetSources(List<ConstraintSource> sources) { }

	private static void GetSources_Injected(IntPtr _unity_self, List<ConstraintSource> sources) { }

	public Vector3 GetTranslationOffset(int index) { }

	[NativeName("GetTranslationOffset")]
	private Vector3 GetTranslationOffsetInternal(int index) { }

	private static void GetTranslationOffsetInternal_Injected(IntPtr _unity_self, int index, out Vector3 ret) { }

	private static void Internal_Create(ParentConstraint self) { }

	public override void RemoveSource(int index) { }

	[NativeName("RemoveSource")]
	private void RemoveSourceInternal(int index) { }

	private static void RemoveSourceInternal_Injected(IntPtr _unity_self, int index) { }

	public override void set_constraintActive(bool value) { }

	private static void set_constraintActive_Injected(IntPtr _unity_self, bool value) { }

	public override void set_locked(bool value) { }

	private static void set_locked_Injected(IntPtr _unity_self, bool value) { }

	public void set_rotationAtRest(Vector3 value) { }

	private static void set_rotationAtRest_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_rotationAxis(Axis value) { }

	private static void set_rotationAxis_Injected(IntPtr _unity_self, Axis value) { }

	public void set_rotationOffsets(Vector3[] value) { }

	private static void set_rotationOffsets_Injected(IntPtr _unity_self, ref ManagedSpanWrapper value) { }

	public void set_translationAtRest(Vector3 value) { }

	private static void set_translationAtRest_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_translationAxis(Axis value) { }

	private static void set_translationAxis_Injected(IntPtr _unity_self, Axis value) { }

	public void set_translationOffsets(Vector3[] value) { }

	private static void set_translationOffsets_Injected(IntPtr _unity_self, ref ManagedSpanWrapper value) { }

	public override void set_weight(float value) { }

	private static void set_weight_Injected(IntPtr _unity_self, float value) { }

	public void SetRotationOffset(int index, Vector3 value) { }

	[NativeName("SetRotationOffset")]
	private void SetRotationOffsetInternal(int index, Vector3 value) { }

	private static void SetRotationOffsetInternal_Injected(IntPtr _unity_self, int index, in Vector3 value) { }

	public override void SetSource(int index, ConstraintSource source) { }

	[NativeName("SetSource")]
	private void SetSourceInternal(int index, ConstraintSource source) { }

	private static void SetSourceInternal_Injected(IntPtr _unity_self, int index, in ConstraintSource source) { }

	public override void SetSources(List<ConstraintSource> sources) { }

	[FreeFunction("ConstraintBindings::SetSources", ThrowsException = True)]
	private static void SetSourcesInternal(ParentConstraint self, List<ConstraintSource> sources) { }

	private static void SetSourcesInternal_Injected(IntPtr self, List<ConstraintSource> sources) { }

	public void SetTranslationOffset(int index, Vector3 value) { }

	[NativeName("SetTranslationOffset")]
	private void SetTranslationOffsetInternal(int index, Vector3 value) { }

	private static void SetTranslationOffsetInternal_Injected(IntPtr _unity_self, int index, in Vector3 value) { }

	private void ValidateSourceIndex(int index) { }

}

