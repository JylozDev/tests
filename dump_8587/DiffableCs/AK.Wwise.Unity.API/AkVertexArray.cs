//Type is in global namespace

[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
public class AkVertexArray : AkBaseArray<AkVertex>
{

	protected virtual int StructureSize
	{
		 get { } //Length: 6
	}

	public AkVertexArray(int count) { }

	protected virtual void CloneIntoReferenceFromIntPtr(IntPtr address, AkVertex other) { }

	protected virtual AkVertex CreateNewReferenceFromIntPtr(IntPtr address) { }

	protected virtual int get_StructureSize() { }

}

