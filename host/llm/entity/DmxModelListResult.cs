namespace LinkToolAddin.host.llm.entity
{
    using System;
    using System.Collections.Generic;

    using System.Globalization;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;

    public partial class DmxModelListResult
    {
        [JsonProperty("data")]
        public Datum[] Data { get; set; }

        [JsonProperty("success")]
        public bool Success { get; set; }
    }

    public partial class Datum
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("object")]
        public Object Object { get; set; }

        [JsonProperty("created")]
        public long Created { get; set; }

        [JsonProperty("owned_by")]
        public string OwnedBy { get; set; }

        [JsonProperty("supported_endpoint_types")]
        public object[] SupportedEndpointTypes { get; set; }
    }

    public enum Object { Model };

    public enum OwnedBy { Ali, Baidu, Coze, Custom, Deepseek, Flux, Jina, Kling, Lingyiwanwu, Midjourney, Minimax, Moonshot, Openai, Siliconflow, Tencent, VertexAi, Xai, Xunfei, Zhipu, Zhipu4V };

    internal static class Converter
    {
        public static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            MetadataPropertyHandling = MetadataPropertyHandling.Ignore,
            DateParseHandling = DateParseHandling.None,
            Converters =
            {
                ObjectConverter.Singleton,
                OwnedByConverter.Singleton,
                new IsoDateTimeConverter { DateTimeStyles = DateTimeStyles.AssumeUniversal }
            },
        };
    }

    internal class ObjectConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(Object) || t == typeof(Object?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            if (value == "model")
            {
                return Object.Model;
            }
            throw new Exception("Cannot unmarshal type Object");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (Object)untypedValue;
            if (value == Object.Model)
            {
                serializer.Serialize(writer, "model");
                return;
            }
            throw new Exception("Cannot marshal type Object");
        }

        public static readonly ObjectConverter Singleton = new ObjectConverter();
    }

    internal class OwnedByConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(OwnedBy) || t == typeof(OwnedBy?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            switch (value)
            {
                case "ali":
                    return OwnedBy.Ali;
                case "baidu":
                    return OwnedBy.Baidu;
                case "coze":
                    return OwnedBy.Coze;
                case "custom":
                    return OwnedBy.Custom;
                case "deepseek":
                    return OwnedBy.Deepseek;
                case "flux":
                    return OwnedBy.Flux;
                case "jina":
                    return OwnedBy.Jina;
                case "kling":
                    return OwnedBy.Kling;
                case "lingyiwanwu":
                    return OwnedBy.Lingyiwanwu;
                case "midjourney":
                    return OwnedBy.Midjourney;
                case "minimax":
                    return OwnedBy.Minimax;
                case "moonshot":
                    return OwnedBy.Moonshot;
                case "openai":
                    return OwnedBy.Openai;
                case "siliconflow":
                    return OwnedBy.Siliconflow;
                case "tencent":
                    return OwnedBy.Tencent;
                case "vertex-ai":
                    return OwnedBy.VertexAi;
                case "xai":
                    return OwnedBy.Xai;
                case "xunfei":
                    return OwnedBy.Xunfei;
                case "zhipu":
                    return OwnedBy.Zhipu;
                case "zhipu_4v":
                    return OwnedBy.Zhipu4V;
            }
            throw new Exception("Cannot unmarshal type OwnedBy");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (OwnedBy)untypedValue;
            switch (value)
            {
                case OwnedBy.Ali:
                    serializer.Serialize(writer, "ali");
                    return;
                case OwnedBy.Baidu:
                    serializer.Serialize(writer, "baidu");
                    return;
                case OwnedBy.Coze:
                    serializer.Serialize(writer, "coze");
                    return;
                case OwnedBy.Custom:
                    serializer.Serialize(writer, "custom");
                    return;
                case OwnedBy.Deepseek:
                    serializer.Serialize(writer, "deepseek");
                    return;
                case OwnedBy.Flux:
                    serializer.Serialize(writer, "flux");
                    return;
                case OwnedBy.Jina:
                    serializer.Serialize(writer, "jina");
                    return;
                case OwnedBy.Kling:
                    serializer.Serialize(writer, "kling");
                    return;
                case OwnedBy.Lingyiwanwu:
                    serializer.Serialize(writer, "lingyiwanwu");
                    return;
                case OwnedBy.Midjourney:
                    serializer.Serialize(writer, "midjourney");
                    return;
                case OwnedBy.Minimax:
                    serializer.Serialize(writer, "minimax");
                    return;
                case OwnedBy.Moonshot:
                    serializer.Serialize(writer, "moonshot");
                    return;
                case OwnedBy.Openai:
                    serializer.Serialize(writer, "openai");
                    return;
                case OwnedBy.Siliconflow:
                    serializer.Serialize(writer, "siliconflow");
                    return;
                case OwnedBy.Tencent:
                    serializer.Serialize(writer, "tencent");
                    return;
                case OwnedBy.VertexAi:
                    serializer.Serialize(writer, "vertex-ai");
                    return;
                case OwnedBy.Xai:
                    serializer.Serialize(writer, "xai");
                    return;
                case OwnedBy.Xunfei:
                    serializer.Serialize(writer, "xunfei");
                    return;
                case OwnedBy.Zhipu:
                    serializer.Serialize(writer, "zhipu");
                    return;
                case OwnedBy.Zhipu4V:
                    serializer.Serialize(writer, "zhipu_4v");
                    return;
            }
            throw new Exception("Cannot marshal type OwnedBy");
        }

        public static readonly OwnedByConverter Singleton = new OwnedByConverter();
    }
}
