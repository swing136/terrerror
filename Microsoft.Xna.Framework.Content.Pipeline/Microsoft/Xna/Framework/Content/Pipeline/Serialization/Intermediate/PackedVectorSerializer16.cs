using System;
using System.Globalization;
using Microsoft.Xna.Framework.Graphics.PackedVector;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000183 RID: 387
	internal class PackedVectorSerializer16<T> : XmlListItemSerializer<T> where T : struct, IPackedVector<ushort>
	{
		// Token: 0x060008C8 RID: 2248 RVA: 0x0002BCA0 File Offset: 0x0002B0A0
		protected internal override void Serialize(IntermediateWriter output, T value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(value.PackedValue.ToString("X4", CultureInfo.InvariantCulture));
		}

		// Token: 0x060008C9 RID: 2249 RVA: 0x0002BCE8 File Offset: 0x0002B0E8
		protected internal override T Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			T result = default(T);
			result.PackedValue = ushort.Parse(input.ReadString(), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			return result;
		}
	}
}
