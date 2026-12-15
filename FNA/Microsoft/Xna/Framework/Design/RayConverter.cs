using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Xna.Framework.Design
{
	// Token: 0x020000FE RID: 254
	public class RayConverter : MathTypeConverter
	{
		// Token: 0x060016D2 RID: 5842 RVA: 0x00038237 File Offset: 0x00036437
		public RayConverter()
		{
			this.supportStringConvert = false;
		}

		// Token: 0x060016D3 RID: 5843 RVA: 0x00038246 File Offset: 0x00036446
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060016D4 RID: 5844 RVA: 0x00038251 File Offset: 0x00036451
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x0003825E File Offset: 0x0003645E
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			return new Ray((Vector3)propertyValues["Position"], (Vector3)propertyValues["Direction"]);
		}
	}
}
