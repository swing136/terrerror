using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x0200019E RID: 414
	[ContentTypeSerializer]
	internal class UInt32Serializer : XmlListItemSerializer<uint>
	{
		// Token: 0x060008F8 RID: 2296 RVA: 0x0002C2FC File Offset: 0x0002B6FC
		public UInt32Serializer() : base("uint")
		{
		}

		// Token: 0x060008F9 RID: 2297 RVA: 0x0002C314 File Offset: 0x0002B714
		protected internal override void Serialize(IntermediateWriter output, uint value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x060008FA RID: 2298 RVA: 0x0002C340 File Offset: 0x0002B740
		protected internal override uint Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return XmlConvert.ToUInt32(input.ReadString());
		}
	}
}
