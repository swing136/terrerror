using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x020001A0 RID: 416
	[ContentTypeSerializer]
	internal class UInt64Serializer : XmlListItemSerializer<ulong>
	{
		// Token: 0x060008FE RID: 2302 RVA: 0x0002C3D4 File Offset: 0x0002B7D4
		public UInt64Serializer() : base("ulong")
		{
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x0002C3EC File Offset: 0x0002B7EC
		protected internal override void Serialize(IntermediateWriter output, ulong value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0002C418 File Offset: 0x0002B818
		protected internal override ulong Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return XmlConvert.ToUInt64(input.ReadString());
		}
	}
}
