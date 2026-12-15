using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x020001A2 RID: 418
	[ContentTypeSerializer]
	internal class DoubleSerializer : XmlListItemSerializer<double>
	{
		// Token: 0x06000904 RID: 2308 RVA: 0x0002C4AC File Offset: 0x0002B8AC
		public DoubleSerializer() : base("double")
		{
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x0002C4C4 File Offset: 0x0002B8C4
		protected internal override void Serialize(IntermediateWriter output, double value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x0002C4F0 File Offset: 0x0002B8F0
		protected internal override double Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return XmlConvert.ToDouble(input.ReadString());
		}
	}
}
