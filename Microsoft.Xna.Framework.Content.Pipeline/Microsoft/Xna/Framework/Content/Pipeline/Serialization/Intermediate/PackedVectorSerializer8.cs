using System;
using System.Globalization;
using Microsoft.Xna.Framework.Graphics.PackedVector;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000182 RID: 386
	internal class PackedVectorSerializer8<T> : XmlListItemSerializer<T> where T : struct, IPackedVector<byte>
	{
		// Token: 0x060008C5 RID: 2245 RVA: 0x0002BBFC File Offset: 0x0002AFFC
		protected internal override void Serialize(IntermediateWriter output, T value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(value.PackedValue.ToString("X2", CultureInfo.InvariantCulture));
		}

		// Token: 0x060008C6 RID: 2246 RVA: 0x0002BC44 File Offset: 0x0002B044
		protected internal override T Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			T result = default(T);
			result.PackedValue = byte.Parse(input.ReadString(), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			return result;
		}
	}
}
