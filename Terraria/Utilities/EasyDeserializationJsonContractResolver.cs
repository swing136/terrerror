using System;
using System.ComponentModel;
using System.Reflection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Terraria.Utilities
{
	// Token: 0x020001FC RID: 508
	public class EasyDeserializationJsonContractResolver : DefaultContractResolver
	{
		// Token: 0x06001E8B RID: 7819 RVA: 0x0052C8E0 File Offset: 0x0052AAE0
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

		// Token: 0x06001E8C RID: 7820 RVA: 0x0052C964 File Offset: 0x0052AB64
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
