using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Xna.Framework.Design
{
	// Token: 0x020000F7 RID: 247
	public class BoundingSphereConverter : MathTypeConverter
	{
		// Token: 0x060016B6 RID: 5814 RVA: 0x00037C40 File Offset: 0x00035E40
		public BoundingSphereConverter()
		{
			this.supportStringConvert = false;
		}

		// Token: 0x060016B7 RID: 5815 RVA: 0x00037C4F File Offset: 0x00035E4F
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x00037C5A File Offset: 0x00035E5A
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x00037C67 File Offset: 0x00035E67
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			return new BoundingSphere((Vector3)propertyValues["Center"], (float)propertyValues["Radius"]);
		}
	}
}
