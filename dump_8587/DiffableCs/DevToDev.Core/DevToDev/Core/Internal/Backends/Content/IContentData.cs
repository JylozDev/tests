namespace DevToDev.Core.Internal.Backends.Content;

internal interface IContentData
{

	public string ContentType
	{
		 get { } //Length: 0
	}

	public Byte[] Data
	{
		 get { } //Length: 0
	}

	public string get_ContentType() { }

	public Byte[] get_Data() { }

	public IContentData GetCompressedContent() { }

	public IContentData GetEncryptedContent() { }

	public string GetExceptionMessage() { }

}

