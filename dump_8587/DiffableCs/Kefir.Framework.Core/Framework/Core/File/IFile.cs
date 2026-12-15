namespace Framework.Core.File;

[NullableContext(1)]
public interface IFile
{

	public void Delete(string filePath) { }

	public bool Exists(string filePath) { }

	public IAwaiter<Byte[]> Load(string filePath) { }

	public IAwaiter<Unit> Save(string filePath, Byte[] bytes) { }

}

