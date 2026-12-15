using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x020001A1 RID: 417
	[ContentTypeSerializer]
	internal class SingleSerializer : XmlListItemSerializer<float>
	{
		// Token: 0x06000901 RID: 2305 RVA: 0x0002C440 File Offset: 0x0002B840
		public SingleSerializer() : base("float")
		{
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x0002C458 File Offset: 0x0002B858
		protected internal override void Serialize(IntermediateWriter output, float value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06000903 RID: 2307 RVA: 0x0002C484 File Offset: 0x0002B884
		protected internal override float Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			return XmlConvert.ToSingle(input.ReadString());
		}
	}
}
