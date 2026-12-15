using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x0200019B RID: 411
	[ContentTypeSerializer]
	internal class Int16Serializer : XmlListItemSerializer<short>
	{
		// Token: 0x060008EF RID: 2287 RVA: 0x0002C1B8 File Offset: 0x0002B5B8
		public Int16Serializer() : base("short")
		{
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0002C1D0 File Offset: 0x0002B5D0
		protected internal override void Serialize(IntermediateWriter output, short value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x060008F1 RID: 2289 RVA: 0x0002C1FC File Offset: 0x0002B5FC
		protected internal override short Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return XmlConvert.ToInt16(input.ReadString());
		}
	}
}
