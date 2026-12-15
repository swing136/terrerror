using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x020001A5 RID: 421
	[ContentTypeSerializer]
	internal class DateTimeSerializer : ContentTypeSerializer<DateTime>
	{
		// Token: 0x0600090D RID: 2317 RVA: 0x0002C5F0 File Offset: 0x0002B9F0
		protected internal override void Serialize(IntermediateWriter output, DateTime value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(XmlConvert.ToString(value, XmlDateTimeSerializationMode.RoundtripKind));
		}

		// Token: 0x0600090E RID: 2318 RVA: 0x0002C620 File Offset: 0x0002BA20
		protected internal override DateTime Deserialize(IntermediateReader input, ContentSerializerAttribute format, DateTime existingInstance)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return XmlConvert.ToDateTime(input.Xml.ReadContentAsString(), XmlDateTimeSerializationMode.RoundtripKind);
		}
	}
}
