using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Xna.Framework.Design
{
	// Token: 0x020000F8 RID: 248
	public class ColorConverter : MathTypeConverter
	{
		// Token: 0x060016BB RID: 5819 RVA: 0x00037C9C File Offset: 0x00035E9C
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text != null)
			{
				string[] array = text.Split(culture.TextInfo.ListSeparator.ToCharArray());
				return new Color(int.Parse(array[0], culture), int.Parse(array[1], culture), int.Parse(array[2], culture), int.Parse(array[3], culture));
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060016BC RID: 5820 RVA: 0x00037D04 File Offset: 0x00035F04
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string))
			{
				Color color = (Color)value;
				return string.Join(culture.TextInfo.ListSeparator + " ", new string[]
				{
					color.R.ToString(culture),
					color.G.ToString(culture),
					color.B.ToString(culture),
					color.A.ToString(culture)
				});
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060016BD RID: 5821 RVA: 0x00037DA4 File Offset: 0x00035FA4
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			return new Color((int)propertyValues["R"], (int)propertyValues["G"], (int)propertyValues["B"], (int)propertyValues["A"]);
		}
	}
}
