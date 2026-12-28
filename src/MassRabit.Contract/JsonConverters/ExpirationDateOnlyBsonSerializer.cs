//using MongoDB.Bson.Serialization;
//using MongoDB.Bson.Serialization.Serializers;
//using System.Globalization;

//namespace MasstransitRabbitMQ.Contract.JsonConverters;

// this file is using for MongoDB Bson Serializer for DateOnly type, but currently not used in the project. If you want to use it, you can uncomment the code and register the serializer in your MongoDB configuration.

//public class ExpirationDateOnlyBsonSerializer : SerializerBase<DateOnly>
//{
//    private const string Format = "MM/yy";

//    public override void Serialize(BsonSerializationContext context, BsonSerializationArgs args, DateOnly value)
//        => context.Writer.WriteString(value.ToString(Format, CultureInfo.InvariantCulture));

//    public override DateOnly Deserialize(BsonDeserializationContext context, BsonDeserializationArgs args)
//        => DateOnly.ParseExact(context.Reader.ReadString(), Format, CultureInfo.InvariantCulture);
//}

