using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x0200017C RID: 380
	[ContentTypeSerializer]
	internal class RectangleSerializer : XmlListItemSerializer<Rectangle>
	{
		// Token: 0x060008AA RID: 2218 RVA: 0x0002B4B4 File Offset: 0x0002A8B4
		protected internal override void Serialize(IntermediateWriter output, Rectangle value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(XmlConvert.ToString(value.X));
			output.Xml.WriteWhitespace(" ");
			output.Xml.WriteString(XmlConvert.ToString(value.Y));
			output.Xml.WriteWhitespace(" ");
			output.Xml.WriteString(XmlConvert.ToString(value.Width));
			output.Xml.WriteWhitespace(" ");
			output.Xml.WriteString(XmlConvert.ToString(value.Height));
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x0002B55C File Offset: 0x0002A95C
		protected internal override Rectangle Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return new Rectangle
			{
				X = XmlConvert.ToInt32(input.ReadString()),
				Y = XmlConvert.ToInt32(input.ReadString()),
				Width = XmlConvert.ToInt32(input.ReadString()),
				Height = XmlConvert.ToInt32(input.ReadString())
			};
		}
	}
}
