namespace Models.Models.Content;

public class ContentDirectory
{
	private readonly IFile _file; //Field offset: 0x10
	private readonly string _path; //Field offset: 0x18

	public ContentDirectory(IFile file, string path) { }

	public Byte[] Read(string fileName) { }

	public IAwaiter<Byte[]> ReadAsync(string fileName) { }

	public void Write(string fileName, Byte[] data) { }

}

