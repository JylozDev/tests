namespace DevToDev.Core.Internal.Domain.Models.ABTests;

internal sealed class RemoteConfigDiff
{
	[CompilerGenerated]
	private readonly HashSet<String> <UpdatedKeys>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly HashSet<String> <DeletedKeys>k__BackingField; //Field offset: 0x18

	public HashSet<String> DeletedKeys
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<String> UpdatedKeys
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RemoteConfigDiff() { }

	public void Add(RemoteConfigDiff diff) { }

	[CompilerGenerated]
	public HashSet<String> get_DeletedKeys() { }

	[CompilerGenerated]
	public HashSet<String> get_UpdatedKeys() { }

}

