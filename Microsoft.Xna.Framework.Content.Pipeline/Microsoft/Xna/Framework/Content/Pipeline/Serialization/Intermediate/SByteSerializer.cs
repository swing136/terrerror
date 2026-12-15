using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x0200019A RID: 410
	[ContentTypeSerializer]
	internal class SByteSerializer : XmlListItemSerializer<sbyte>
	{
		// Token: 0x060008EC RID: 2284 RVA: 0x0002C14C File Offset: 0x0002B54C
		public SByteSerializer() : base("sbyte")
		{
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0002C164 File Offset: 0x0002B564
		protected internal override void Serialize(IntermediateWriter output, sbyte value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x0002C190 File Offset: 0x0002B590
		protected internal override sbyte Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return XmlConvert.ToSByte(input.ReadString());
		}
	}
}
