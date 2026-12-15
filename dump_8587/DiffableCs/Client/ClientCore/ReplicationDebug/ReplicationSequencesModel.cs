namespace ClientCore.ReplicationDebug;

public class ReplicationSequencesModel
{
	private readonly Dictionary<String, List`1<Int32>> _sequences; //Field offset: 0x10

	public IEnumerable<String> Tags
	{
		 get { } //Length: 68
	}

	public int TagsCount
	{
		 get { } //Length: 68
	}

	public ReplicationSequencesModel() { }

	public void Add(string tag, int value) { }

	public void Clear() { }

	public IEnumerable<String> get_Tags() { }

	public int get_TagsCount() { }

	public IEnumerable<Int32> GetSequence(string tag) { }

	public int GetTagSequenceLength(string tag) { }

}

