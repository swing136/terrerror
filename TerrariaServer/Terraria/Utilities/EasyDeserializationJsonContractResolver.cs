using System;
using System.ComponentModel;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Terraria.Utilities
{
	// Token: 0x020001BB RID: 443
	public class EasyDeserializationJsonContractResolver : DefaultContractResolver
	{
		// Token: 0x06001B0D RID: 6925 RVA: 0x004FB028 File Offset: 0x004F9228
		protected override JsonContract CreateContract(Type objectType)
		{
			JsonContract jsonContract = base.CreateContract(objectType);
			if (jsonContract is JsonStringContract && objectType != typeof(string))
			{
				TypeConverter converter = TypeDescriptor.GetConverter(objectType);
				if (converter != null && converter.CanConvertTo(typeof(string)) && !converter.CanConvertFrom(typeof(string)))
				{
					jsonContract = base.CreateObjectContract(objectType);
				}
			}
			if (objectType.IsArray || objectType.IsValueType)
			{
				jsonContract.IsReference = new bool?(false);
			}
			return jsonContract;
		}

		// Token: 0x06001B0E RID: 6926 RVA: 0x004FB0AC File Offset: 0x004F92AC
		protected override JsonProperty CreateProperty(MemberInfo member, MemberSerialization memberSerialization)
		{
			JsonProperty jsonProperty = base.CreateProperty(member, memberSerialization);
			if (!jsonProperty.Writable)
			{
				jsonProperty.Ignored = true;
			}
			return jsonProperty;
		}
	}
}
