using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Xna.Framework.Design
{
	// Token: 0x020000FD RID: 253
	public class QuaternionConverter : MathTypeConverter
	{
		// Token: 0x060016CF RID: 5839 RVA: 0x000380E4 File Offset: 0x000362E4
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text != null)
			{
				string[] array = text.Split(culture.TextInfo.ListSeparator.ToCharArray());
				return new Quaternion(float.Parse(array[0], culture), float.Parse(array[1], culture), float.Parse(array[2], culture), float.Parse(array[3], culture));
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060016D0 RID: 5840 RVA: 0x0003814C File Offset: 0x0003634C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string))
			{
				Quaternion quaternion = (Quaternion)value;
				return string.Join(culture.TextInfo.ListSeparator + " ", new string[]
				{
					quaternion.X.ToString(culture),
					quaternion.Y.ToString(culture),
					quaternion.Z.ToString(culture),
					quaternion.W.ToString(culture)
				});
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x000381E0 File Offset: 0x000363E0
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			return new Quaternion((float)propertyValues["X"], (float)propertyValues["Y"], (float)propertyValues["Z"], (float)propertyValues["W"]);
		}
	}
}
