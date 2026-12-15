namespace Tripolygon.UModelerX.Runtime;

public abstract class ElemSelectionCommandCommon : UMXModelerCommandBase
{
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <OriginalVertexIDs>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <OriginalEdgeIDs>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <OriginalFaceIDs>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <OriginalLoopIDs>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <OriginalUVIDs>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[SerializeField]
	private bool <IsSoftSelection>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <SoftSelectionCurve>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private float <SelectionRange>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <OriginalSoftVertexIDs>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	private Single[] <OriginalSoftVertexWeights>k__BackingField; //Field offset: 0xA0

	public bool IsSoftSelection
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public virtual UMXCommandModificationType ModificationType
	{
		 get { } //Length: 6
	}

	public private Int32[] OriginalEdgeIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Int32[] OriginalFaceIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Int32[] OriginalLoopIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Int32[] OriginalSoftVertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Single[] OriginalSoftVertexWeights
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Int32[] OriginalUVIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Int32[] OriginalVertexIDs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public float SelectionRange
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		 set { } //Length: 591
	}

	public AnimationCurve SoftSelectionCurve
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	protected ElemSelectionCommandCommon() { }

	[CompilerGenerated]
	public bool get_IsSoftSelection() { }

	public virtual UMXCommandModificationType get_ModificationType() { }

	[CompilerGenerated]
	public Int32[] get_OriginalEdgeIDs() { }

	[CompilerGenerated]
	public Int32[] get_OriginalFaceIDs() { }

	[CompilerGenerated]
	public Int32[] get_OriginalLoopIDs() { }

	[CompilerGenerated]
	public Int32[] get_OriginalSoftVertexIDs() { }

	[CompilerGenerated]
	public Single[] get_OriginalSoftVertexWeights() { }

	[CompilerGenerated]
	public Int32[] get_OriginalUVIDs() { }

	[CompilerGenerated]
	public Int32[] get_OriginalVertexIDs() { }

	[CompilerGenerated]
	public float get_SelectionRange() { }

	[CompilerGenerated]
	public AnimationCurve get_SoftSelectionCurve() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected void RevertSelection() { }

	[CompilerGenerated]
	public void set_IsSoftSelection(bool value) { }

	[CompilerGenerated]
	private void set_OriginalEdgeIDs(Int32[] value) { }

	[CompilerGenerated]
	private void set_OriginalFaceIDs(Int32[] value) { }

	[CompilerGenerated]
	private void set_OriginalLoopIDs(Int32[] value) { }

	[CompilerGenerated]
	private void set_OriginalSoftVertexIDs(Int32[] value) { }

	[CompilerGenerated]
	private void set_OriginalSoftVertexWeights(Single[] value) { }

	[CompilerGenerated]
	private void set_OriginalUVIDs(Int32[] value) { }

	[CompilerGenerated]
	private void set_OriginalVertexIDs(Int32[] value) { }

	[CompilerGenerated]
	public void set_SelectionRange(float value) { }

	[CompilerGenerated]
	public void set_SoftSelectionCurve(AnimationCurve value) { }

	protected void StoreOriginalElementIDs() { }

	protected void UpdateSelection() { }

	protected void UpdateSoftSelection() { }

}

