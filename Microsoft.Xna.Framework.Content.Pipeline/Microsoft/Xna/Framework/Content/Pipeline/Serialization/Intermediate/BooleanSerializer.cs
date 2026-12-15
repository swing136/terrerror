using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x020001A3 RID: 419
	[ContentTypeSerializer]
	internal class BooleanSerializer : XmlListItemSerializer<bool>
	{
		// Token: 0x06000907 RID: 2311 RVA: 0x0002C518 File Offset: 0x0002B918
		public BooleanSerializer() : base("bool")
		{
		}

		// Token: 0x06000908 RID: 2312 RVA: 0x0002C530 File Offset: 0x0002B930
		protected internal override void Serialize(IntermediateWriter output, bool value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x0002C55C File Offset: 0x0002B95C
		protected internal override bool Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return XmlConvert.ToBoolean(input.ReadString());
		}
	}
}
