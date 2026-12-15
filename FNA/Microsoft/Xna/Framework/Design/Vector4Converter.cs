using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Xna.Framework.Design
{
	// Token: 0x02000102 RID: 258
	public class Vector4Converter : MathTypeConverter
	{
		// Token: 0x060016E2 RID: 5858 RVA: 0x0003852C File Offset: 0x0003672C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text != null)
			{
				string[] array = text.Split(culture.TextInfo.ListSeparator.ToCharArray());
				return new Vector4(float.Parse(array[0], culture), float.Parse(array[1], culture), float.Parse(array[2], culture), float.Parse(array[3], culture));
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x00038594 File Offset: 0x00036794
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string))
			{
				Vector4 vector = (Vector4)value;
				return string.Join(culture.TextInfo.ListSeparator + " ", new string[]
				{
					vector.X.ToString(culture),
					vector.Y.ToString(culture),
					vector.Z.ToString(culture),
					vector.W.ToString(culture)
				});
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x00038628 File Offset: 0x00036828
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			return new Vector4((float)propertyValues["X"], (float)propertyValues["Y"], (float)propertyValues["Z"], (float)propertyValues["W"]);
		}
	}
}
