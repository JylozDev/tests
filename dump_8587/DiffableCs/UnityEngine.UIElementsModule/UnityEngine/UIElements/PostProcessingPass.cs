namespace UnityEngine.UIElements;

public struct PostProcessingPass
{
	internal sealed class ApplyFilterPassSettingsDelegate : MulticastDelegate
	{

		public ApplyFilterPassSettingsDelegate(object object, IntPtr method) { }

		public override void Invoke(MaterialPropertyBlock mpb, FilterPassContext context) { }

	}

	internal sealed class ComputeRequiredMarginsDelegate : MulticastDelegate
	{

		public ComputeRequiredMarginsDelegate(object object, IntPtr method) { }

		public override PostProcessingMargins Invoke(FilterFunction func) { }

	}

	[Obsolete("This delegate will be removed. Use ApplyFilterPassSettingsDelegate instead.")]
	internal sealed class PrepareMaterialPropertyBlockDelegate : MulticastDelegate
	{

		public PrepareMaterialPropertyBlockDelegate(object object, IntPtr method) { }

		public override void Invoke(MaterialPropertyBlock mpb, FilterFunction func) { }

	}

	[DontCreateProperty]
	[SerializeField]
	private Material m_Material; //Field offset: 0x0
	[DontCreateProperty]
	[SerializeField]
	private int m_PassIndex; //Field offset: 0x8
	[DontCreateProperty]
	[SerializeField]
	private ParameterBinding[] m_ParameterBindings; //Field offset: 0x10
	[SerializeField]
	private PostProcessingMargins m_ReadMargins; //Field offset: 0x18
	[DontCreateProperty]
	[SerializeField]
	private PostProcessingMargins m_WriteMargins; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private PrepareMaterialPropertyBlockDelegate <prepareMaterialPropertyBlockCallback>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private ApplyFilterPassSettingsDelegate <applySettingsCallback>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private ComputeRequiredMarginsDelegate <computeRequiredReadMarginsCallback>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private ComputeRequiredMarginsDelegate <computeRequiredWriteMarginsCallback>k__BackingField; //Field offset: 0x50

	public ApplyFilterPassSettingsDelegate applySettingsCallback
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ComputeRequiredMarginsDelegate computeRequiredReadMarginsCallback
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ComputeRequiredMarginsDelegate computeRequiredWriteMarginsCallback
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CreateProperty]
	public Material material
	{
		 get { } //Length: 4
		 set { } //Length: 8
	}

	[CreateProperty]
	public ParameterBinding[] parameterBindings
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	[CreateProperty]
	public int passIndex
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	internal PostProcessingMargins readMargins
	{
		internal get { } //Length: 11
		internal set { } //Length: 8
	}

	[CreateProperty]
	public PostProcessingMargins writeMargins
	{
		 get { } //Length: 11
		 set { } //Length: 8
	}

	[CompilerGenerated]
	[IsReadOnly]
	public ApplyFilterPassSettingsDelegate get_applySettingsCallback() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ComputeRequiredMarginsDelegate get_computeRequiredReadMarginsCallback() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ComputeRequiredMarginsDelegate get_computeRequiredWriteMarginsCallback() { }

	public Material get_material() { }

	public ParameterBinding[] get_parameterBindings() { }

	public int get_passIndex() { }

	internal PostProcessingMargins get_readMargins() { }

	public PostProcessingMargins get_writeMargins() { }

	[CompilerGenerated]
	public void set_applySettingsCallback(ApplyFilterPassSettingsDelegate value) { }

	[CompilerGenerated]
	public void set_computeRequiredReadMarginsCallback(ComputeRequiredMarginsDelegate value) { }

	[CompilerGenerated]
	public void set_computeRequiredWriteMarginsCallback(ComputeRequiredMarginsDelegate value) { }

	public void set_material(Material value) { }

	public void set_parameterBindings(ParameterBinding[] value) { }

	public void set_passIndex(int value) { }

	internal void set_readMargins(PostProcessingMargins value) { }

	public void set_writeMargins(PostProcessingMargins value) { }

}

