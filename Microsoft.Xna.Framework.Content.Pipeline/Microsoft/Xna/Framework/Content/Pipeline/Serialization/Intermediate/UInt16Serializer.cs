using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x0200019C RID: 412
	[ContentTypeSerializer]
	internal class UInt16Serializer : XmlListItemSerializer<ushort>
	{
		// Token: 0x060008F2 RID: 2290 RVA: 0x0002C224 File Offset: 0x0002B624
		public UInt16Serializer() : base("ushort")
		{
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x0002C23C File Offset: 0x0002B63C
		protected internal override void Serialize(IntermediateWriter output, ushort value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0002C268 File Offset: 0x0002B668
		protected internal override ushort Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return XmlConvert.ToUInt16(input.ReadString());
		}
	}
}
