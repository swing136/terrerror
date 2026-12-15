using System;
using System.Globalization;
using Microsoft.Xna.Framework.Graphics.PackedVector;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Intermediate
{
	// Token: 0x02000185 RID: 389
	internal class PackedVectorSerializer64<T> : XmlListItemSerializer<T> where T : struct, IPackedVector<ulong>
	{
		// Token: 0x060008CE RID: 2254 RVA: 0x0002BDE8 File Offset: 0x0002B1E8
		protected internal override void Serialize(IntermediateWriter output, T value, ContentSerializerAttribute format)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			output.Xml.WriteString(value.PackedValue.ToString("X16", CultureInfo.InvariantCulture));
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x0002BE30 File Offset: 0x0002B230
		protected internal override T Deserialize(XmlListReader input)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			T result = default(T);
			result.PackedValue = ulong.Parse(input.ReadString(), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
			return result;
		}
	}
}
