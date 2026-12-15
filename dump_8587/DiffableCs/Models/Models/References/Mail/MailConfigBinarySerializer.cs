namespace Models.References.Mail;

[Extension]
public static class MailConfigBinarySerializer
{

	[Extension]
	public static bool TryReadMailConfig(IBinaryReadStream stream0, out MailConfig value0) { }

	[Extension]
	public static void WriteMailConfig(IBinaryWriteStream stream0, MailConfig value) { }

}

