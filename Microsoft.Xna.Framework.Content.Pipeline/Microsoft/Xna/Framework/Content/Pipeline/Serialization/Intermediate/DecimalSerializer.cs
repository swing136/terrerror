using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x020001A7 RID: 423
	[ContentTypeSerializer]
	internal class DecimalSerializer : ContentTypeSerializer<decimal>
	{
		// Token: 0x06000913 RID: 2323 RVA: 0x0002C6CC File Offset: 0x0002BACC
		protected internal override void Serialize(IntermediateWriter output, decimal value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x0002C6F8 File Offset: 0x0002BAF8
		protected internal override decimal Deserialize(IntermediateReader input, ContentSerializerAttribute format, decimal existingInstance)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return XmlConvert.ToDecimal(input.Xml.ReadContentAsString());
		}
	}
}
