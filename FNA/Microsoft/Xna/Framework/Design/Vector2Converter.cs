using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Xna.Framework.Design
{
	// Token: 0x02000100 RID: 256
	public class Vector2Converter : MathTypeConverter
	{
		// Token: 0x060016DA RID: 5850 RVA: 0x00038308 File Offset: 0x00036508
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text != null)
			{
				string[] array = text.Split(culture.TextInfo.ListSeparator.ToCharArray());
				return new Vector2(float.Parse(array[0], culture), float.Parse(array[1], culture));
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x0003835C File Offset: 0x0003655C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string))
			{
				Vector2 vector = (Vector2)value;
				return string.Join(culture.TextInfo.ListSeparator + " ", new string[]
				{
					vector.X.ToString(culture),
					vector.Y.ToString(culture)
				});
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x000383CF File Offset: 0x000365CF
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			return new Vector2((float)propertyValues["X"], (float)propertyValues["Y"]);
		}
	}
}
