namespace DevToDev.Core.Internal.Backends.Content;

internal class ContentData : IContentData
{
	private const int COMPRESSION_LEVEL = 4; //Field offset: 0x0
	private const string CONTENT_ZSTD_TYPE_HEADER = "application/zstd"; //Field offset: 0x0
	private const string CONTENT_JSON_TYPE_HEADER = "application/json"; //Field offset: 0x0
	private const string CONTENT_ENCRYPTED_TYPE_HEADER = "application/json"; //Field offset: 0x0
	private ICompressor compressor; //Field offset: 0x10
	private IEncryptor encryptor; //Field offset: 0x18
	private string contentType; //Field offset: 0x20
	private Byte[] data; //Field offset: 0x28
	private string exceptionMessage; //Field offset: 0x30

	public override string ContentType
	{
		 get { } //Length: 5
	}

	public override Byte[] Data
	{
		 get { } //Length: 5
	}

	public ContentData(ICompressor compressor, Byte[] data) { }

	public override string get_ContentType() { }

	public override Byte[] get_Data() { }

	public override IContentData GetCompressedContent() { }

	public override IContentData GetEncryptedContent() { }

	public override string GetExceptionMessage() { }

}

