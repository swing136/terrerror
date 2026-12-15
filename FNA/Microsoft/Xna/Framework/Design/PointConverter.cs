using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Xna.Framework.Design
{
	// Token: 0x020000FC RID: 252
	public class PointConverter : MathTypeConverter
	{
		// Token: 0x060016CB RID: 5835 RVA: 0x00037FE8 File Offset: 0x000361E8
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text != null)
			{
				string[] array = text.Split(culture.TextInfo.ListSeparator.ToCharArray());
				return new Point(int.Parse(array[0], culture), int.Parse(array[1], culture));
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060016CC RID: 5836 RVA: 0x0003803C File Offset: 0x0003623C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string))
			{
				Point point = (Point)value;
				return string.Join(culture.TextInfo.ListSeparator + " ", new string[]
				{
					point.X.ToString(culture),
					point.Y.ToString(culture)
				});
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x000380AF File Offset: 0x000362AF
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			return new Point((int)propertyValues["X"], (int)propertyValues["Y"]);
		}
	}
}
