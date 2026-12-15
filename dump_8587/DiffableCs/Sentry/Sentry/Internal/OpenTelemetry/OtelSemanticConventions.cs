namespace Sentry.Internal.OpenTelemetry;

[Nullable(0)]
[NullableContext(1)]
internal static class OtelSemanticConventions
{
	public const string AttributeNetTransport = "net.transport"; //Field offset: 0x0
	public const string AttributeMessagingProtocol = "messaging.protocol"; //Field offset: 0x0
	public const string AttributeMessagingTempDestination = "messaging.temp_destination"; //Field offset: 0x0
	public const string AttributeMessagingDestinationKind = "messaging.destination_kind"; //Field offset: 0x0
	public const string AttributeMessagingDestination = "messaging.destination"; //Field offset: 0x0
	public const string AttributeMessagingSystem = "messaging.system"; //Field offset: 0x0
	public const string AttributeFaasCron = "faas.cron"; //Field offset: 0x0
	public const string AttributeFaasTime = "faas.time"; //Field offset: 0x0
	public const string AttributeFaasDocumentName = "faas.document.name"; //Field offset: 0x0
	public const string AttributeFaasDocumentTime = "faas.document.time"; //Field offset: 0x0
	public const string AttributeFaasDocumentOperation = "faas.document.operation"; //Field offset: 0x0
	public const string AttributeFaasDocumentCollection = "faas.document.collection"; //Field offset: 0x0
	public const string AttributeFaasExecution = "faas.execution"; //Field offset: 0x0
	public const string AttributeFaasTrigger = "faas.trigger"; //Field offset: 0x0
	public const string AttributeMessageUncompressedSize = "message.uncompressed_size"; //Field offset: 0x0
	public const string AttributeMessageCompressedSize = "message.compressed_size"; //Field offset: 0x0
	public const string AttributeMessageId = "message.id"; //Field offset: 0x0
	public const string AttributeMessageType = "message.type"; //Field offset: 0x0
	public const string AttributeMessagingProtocolVersion = "messaging.protocol_version"; //Field offset: 0x0
	public const string AttributeMessagingUrl = "messaging.url"; //Field offset: 0x0
	public const string AttributeMessagingMessageId = "messaging.message_id"; //Field offset: 0x0
	public const string AttributeMessagingConversationId = "messaging.conversation_id"; //Field offset: 0x0
	public const string AttributeUrlScheme = "url.scheme"; //Field offset: 0x0
	public const string AttributeUrlPath = "url.path"; //Field offset: 0x0
	public const string AttributeUrlFull = "url.full"; //Field offset: 0x0
	public const string AttributeServerSocketAddress = "server.socket.address"; //Field offset: 0x0
	public const string AttributeServerPort = "server.port"; //Field offset: 0x0
	public const string AttributeServerAddress = "server.address"; //Field offset: 0x0
	public const string AttributeNetworkProtocolVersion = "network.protocol.version"; //Field offset: 0x0
	public const string AttributeHttpResponseStatusCode = "http.response.status_code"; //Field offset: 0x0
	public const string AttributeRpcGrpcStatusCode = "rpc.grpc.status_code"; //Field offset: 0x0
	public const string AttributeHttpRequestMethod = "http.request.method"; //Field offset: 0x0
	public const string AttributeClientAddress = "client.address"; //Field offset: 0x0
	public const string AttributeExceptionStacktrace = "exception.stacktrace"; //Field offset: 0x0
	public const string AttributeExceptionMessage = "exception.message"; //Field offset: 0x0
	public const string AttributeExceptionType = "exception.type"; //Field offset: 0x0
	public const string AttributeExceptionEventName = "exception"; //Field offset: 0x0
	public const string AttributeMessagingOperation = "messaging.operation"; //Field offset: 0x0
	public const string AttributeMessagingPayloadCompressedSize = "messaging.message_payload_compressed_size_bytes"; //Field offset: 0x0
	public const string AttributeMessagingPayloadSize = "messaging.message_payload_size_bytes"; //Field offset: 0x0
	public const string AttributeClientPort = "client.port"; //Field offset: 0x0
	public const string AttributeRpcMethod = "rpc.method"; //Field offset: 0x0
	public const string AttributeRpcService = "rpc.service"; //Field offset: 0x0
	public const string AttributeRpcSystem = "rpc.system"; //Field offset: 0x0
	public const string AttributeHttpFlavor = "http.flavor"; //Field offset: 0x0
	public const string AttributeHttpStatusText = "http.status_text"; //Field offset: 0x0
	public const string AttributeHttpStatusCode = "http.status_code"; //Field offset: 0x0
	public const string AttributeHttpScheme = "http.scheme"; //Field offset: 0x0
	public const string AttributeHttpHost = "http.host"; //Field offset: 0x0
	public const string AttributeHttpTarget = "http.target"; //Field offset: 0x0
	public const string AttributeHttpUrl = "http.url"; //Field offset: 0x0
	public const string AttributeHttpMethod = "http.method"; //Field offset: 0x0
	public const string AttributeHttpServerName = "http.server_name"; //Field offset: 0x0
	public const string AttributePeerService = "peer.service"; //Field offset: 0x0
	public const string AttributeEnduserRole = "enduser.role"; //Field offset: 0x0
	public const string AttributeEnduserId = "enduser.id"; //Field offset: 0x0
	public const string AttributeNetHostName = "net.host.name"; //Field offset: 0x0
	public const string AttributeNetHostPort = "net.host.port"; //Field offset: 0x0
	public const string AttributeNetHostIp = "net.host.ip"; //Field offset: 0x0
	public const string AttributeNetPeerName = "net.peer.name"; //Field offset: 0x0
	public const string AttributeNetPeerPort = "net.peer.port"; //Field offset: 0x0
	public const string AttributeNetPeerIp = "net.peer.ip"; //Field offset: 0x0
	public const string AttributeEnduserScope = "enduser.scope"; //Field offset: 0x0
	public const string AttributeUrlQuery = "url.query"; //Field offset: 0x0
	public const string AttributeHttpRoute = "http.route"; //Field offset: 0x0
	public const string AttributeHttpUserAgent = "http.user_agent"; //Field offset: 0x0
	public const string AttributeDbMongoDbCollection = "db.mongodb.collection"; //Field offset: 0x0
	public const string AttributeDbRedisDatabaseIndex = "db.redis.database_index"; //Field offset: 0x0
	public const string AttributeDbHBaseNamespace = "db.hbase.namespace"; //Field offset: 0x0
	public const string AttributeDbCassandraKeyspace = "db.cassandra.keyspace"; //Field offset: 0x0
	public const string AttributeDbUrl = "db.url"; //Field offset: 0x0
	public const string AttributeDbInstance = "db.instance"; //Field offset: 0x0
	public const string AttributeDbOperation = "db.operation"; //Field offset: 0x0
	public const string AttributeDbStatement = "db.statement"; //Field offset: 0x0
	public const string AttributeHttpClientIP = "http.client_ip"; //Field offset: 0x0
	public const string AttributeDbName = "db.name"; //Field offset: 0x0
	public const string AttributeDbMsSqlInstanceName = "db.mssql.instance_name"; //Field offset: 0x0
	public const string AttributeDbUser = "db.user"; //Field offset: 0x0
	public const string AttributeDbConnectionString = "db.connection_string"; //Field offset: 0x0
	public const string AttributeDbSystem = "db.system"; //Field offset: 0x0
	public const string AttributeHttpResponseContentLengthUncompressed = "http.response_content_length_uncompressed"; //Field offset: 0x0
	public const string AttributeHttpResponseContentLength = "http.response_content_length"; //Field offset: 0x0
	public const string AttributeHttpRequestContentLengthUncompressed = "http.request_content_length_uncompressed"; //Field offset: 0x0
	public const string AttributeHttpRequestContentLength = "http.request_content_length"; //Field offset: 0x0
	public const string AttributeDbJdbcDriverClassName = "db.jdbc.driver_classname"; //Field offset: 0x0
	public const string AttributeUserAgentOriginal = "user_agent.original"; //Field offset: 0x0

}

