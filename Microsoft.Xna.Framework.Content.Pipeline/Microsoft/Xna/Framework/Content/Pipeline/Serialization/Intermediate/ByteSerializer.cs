using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000199 RID: 409
	[ContentTypeSerializer]
	internal class ByteSerializer : XmlListItemSerializer<byte>
	{
		// Token: 0x060008E9 RID: 2281 RVA: 0x0002C0E0 File Offset: 0x0002B4E0
		public ByteSerializer() : base("byte")
		{
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0002C0F8 File Offset: 0x0002B4F8
		protected internal override void Serialize(IntermediateWriter output, byte value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0002C124 File Offset: 0x0002B524
		protected internal override byte Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return XmlConvert.ToByte(input.ReadString());
		}
	}
}
