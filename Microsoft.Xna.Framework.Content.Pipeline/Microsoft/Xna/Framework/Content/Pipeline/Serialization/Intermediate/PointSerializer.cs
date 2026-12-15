using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x0200017B RID: 379
	[ContentTypeSerializer]
	internal class PointSerializer : XmlListItemSerializer<Point>
	{
		// Token: 0x060008A7 RID: 2215 RVA: 0x0002B3FC File Offset: 0x0002A7FC
		protected internal override void Serialize(IntermediateWriter output, Point value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(XmlConvert.ToString(value.X));
			output.Xml.WriteWhitespace(" ");
			output.Xml.WriteString(XmlConvert.ToString(value.Y));
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x0002B458 File Offset: 0x0002A858
		protected internal override Point Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return new Point
			{
				X = XmlConvert.ToInt32(input.ReadString()),
				Y = XmlConvert.ToInt32(input.ReadString())
			};
		}
	}
}
