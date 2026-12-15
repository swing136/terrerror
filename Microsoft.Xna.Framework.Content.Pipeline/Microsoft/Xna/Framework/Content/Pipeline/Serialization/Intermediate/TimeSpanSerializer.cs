using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x020001A6 RID: 422
	[ContentTypeSerializer]
	internal class TimeSpanSerializer : ContentTypeSerializer<TimeSpan>
	{
		// Token: 0x06000910 RID: 2320 RVA: 0x0002C660 File Offset: 0x0002BA60
		protected internal override void Serialize(IntermediateWriter output, TimeSpan value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06000911 RID: 2321 RVA: 0x0002C68C File Offset: 0x0002BA8C
		protected internal override TimeSpan Deserialize(IntermediateReader input, ContentSerializerAttribute format, TimeSpan existingInstance)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return XmlConvert.ToTimeSpan(input.Xml.ReadContentAsString());
		}
	}
}
