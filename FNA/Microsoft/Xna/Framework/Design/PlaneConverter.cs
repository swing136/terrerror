using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Xna.Framework.Design
{
	// Token: 0x020000FB RID: 251
	public class PlaneConverter : MathTypeConverter
	{
		// Token: 0x060016C7 RID: 5831 RVA: 0x00037F97 File Offset: 0x00036197
		public PlaneConverter()
		{
			this.supportStringConvert = false;
		}

		// Token: 0x060016C8 RID: 5832 RVA: 0x00037FA6 File Offset: 0x000361A6
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x00037FB3 File Offset: 0x000361B3
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			return new Plane((Vector3)propertyValues["Normal"], (float)propertyValues["D"]);
		}
	}
}
