using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x0200019D RID: 413
	[ContentTypeSerializer]
	internal class Int32Serializer : XmlListItemSerializer<int>
	{
		// Token: 0x060008F5 RID: 2293 RVA: 0x0002C290 File Offset: 0x0002B690
		public Int32Serializer() : base("int")
		{
		}

		// Token: 0x060008F6 RID: 2294 RVA: 0x0002C2A8 File Offset: 0x0002B6A8
		protected internal override void Serialize(IntermediateWriter output, int value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x060008F7 RID: 2295 RVA: 0x0002C2D4 File Offset: 0x0002B6D4
		protected internal override int Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return XmlConvert.ToInt32(input.ReadString());
		}
	}
}
