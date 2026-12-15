namespace Tripolygon.UModeler.UI;

public sealed class ApplicationInitializedEventArgs : EventArgs
{
	[CompilerGenerated]
	private readonly bool <IsReloading>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly bool <IsPlaying>k__BackingField; //Field offset: 0x11

	public bool IsPlaying
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsReloading
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ApplicationInitializedEventArgs() { }

	public ApplicationInitializedEventArgs(bool isReloading, bool isPlaying) { }

	[CompilerGenerated]
	public bool get_IsPlaying() { }

	[CompilerGenerated]
	public bool get_IsReloading() { }

}

