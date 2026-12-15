using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x020001A4 RID: 420
	[ContentTypeSerializer]
	internal class CharSerializer : ContentTypeSerializer<char>
	{
		// Token: 0x0600090A RID: 2314 RVA: 0x0002C584 File Offset: 0x0002B984
		protected internal override void Serialize(IntermediateWriter output, char value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0002C5B0 File Offset: 0x0002B9B0
		protected internal override char Deserialize(IntermediateReader input, ContentSerializerAttribute format, char existingInstance)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return XmlConvert.ToChar(input.Xml.ReadContentAsString());
		}
	}
}
