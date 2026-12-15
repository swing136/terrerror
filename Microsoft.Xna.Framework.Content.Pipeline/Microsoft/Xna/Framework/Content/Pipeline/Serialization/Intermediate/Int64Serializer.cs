using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x0200019F RID: 415
	[ContentTypeSerializer]
	internal class Int64Serializer : XmlListItemSerializer<long>
	{
		// Token: 0x060008FB RID: 2299 RVA: 0x0002C368 File Offset: 0x0002B768
		public Int64Serializer() : base("long")
		{
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x0002C380 File Offset: 0x0002B780
		protected internal override void Serialize(IntermediateWriter output, long value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x0002C3AC File Offset: 0x0002B7AC
		protected internal override long Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return XmlConvert.ToInt64(input.ReadString());
		}
	}
}
