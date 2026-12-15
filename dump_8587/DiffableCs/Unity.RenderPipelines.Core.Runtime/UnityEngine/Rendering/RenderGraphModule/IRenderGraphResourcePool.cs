namespace UnityEngine.Rendering.RenderGraphModule;

internal abstract class IRenderGraphResourcePool
{
	[CompilerGenerated]
	private bool <IntraFrameMemoryAliasing>k__BackingField; //Field offset: 0x10

	public bool IntraFrameMemoryAliasing
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	protected IRenderGraphResourcePool() { }

	public abstract void CheckFrameAllocation(bool onException, int frameIndex) { }

	public abstract void Cleanup() { }

	[CompilerGenerated]
	public bool get_IntraFrameMemoryAliasing() { }

	public abstract void LogResources(RenderGraphLogger logger) { }

	public abstract void PurgeUnusedResources(int currentFrameIndex) { }

	[CompilerGenerated]
	public void set_IntraFrameMemoryAliasing(bool value) { }

}

