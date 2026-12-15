using System;
using System.Xml;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000174 RID: 372
	internal abstract class MathTypeSerializer<T> : XmlListItemSerializer<T>
	{
		// Token: 0x06000891 RID: 2193 RVA: 0x0002AE08 File Offset: 0x0002A208
		protected static void WritePart(IntermediateWriter output, float value)
		{
			output.Xml.WriteString(XmlConvert.ToString(value));
			output.Xml.WriteWhitespace(" ");
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0002AE38 File Offset: 0x0002A238
		protected static void WriteLast(IntermediateWriter output, float value)
		{
			output.Xml.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x0002AE58 File Offset: 0x0002A258
		protected static float ReadSingle(XmlListReader input)
		{
			return XmlConvert.ToSingle(input.ReadString());
		}
	}
}
