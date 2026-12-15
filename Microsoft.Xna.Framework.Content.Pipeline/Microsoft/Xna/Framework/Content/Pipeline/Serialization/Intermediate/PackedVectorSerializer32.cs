using System;
using System.Globalization;
using Microsoft.Xna.Framework.Graphics.PackedVector;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000184 RID: 388
	internal class PackedVectorSerializer32<T> : XmlListItemSerializer<T> where T : struct, IPackedVector<uint>
	{
		// Token: 0x060008CB RID: 2251 RVA: 0x0002BD44 File Offset: 0x0002B144
		protected internal override void Serialize(IntermediateWriter output, T value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(value.PackedValue.ToString("X8", CultureInfo.InvariantCulture));
		}

		// Token: 0x060008CC RID: 2252 RVA: 0x0002BD8C File Offset: 0x0002B18C
		protected internal override T Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			T result = default(T);
			result.PackedValue = uint.Parse(input.ReadString(), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			return result;
		}
	}
}
