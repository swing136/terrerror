using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Xna.Framework.Design
{
	// Token: 0x020000F6 RID: 246
	public class BoundingBoxConverter : MathTypeConverter
	{
		// Token: 0x060016B2 RID: 5810 RVA: 0x00037BED File Offset: 0x00035DED
		public BoundingBoxConverter()
		{
			this.supportStringConvert = false;
		}

		// Token: 0x060016B3 RID: 5811 RVA: 0x00037BFC File Offset: 0x00035DFC
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060016B4 RID: 5812 RVA: 0x00037C07 File Offset: 0x00035E07
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060016B5 RID: 5813 RVA: 0x00037C14 File Offset: 0x00035E14
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			return new BoundingBox((Vector3)propertyValues["Min"], (Vector3)propertyValues["Max"]);
		}
	}
}
