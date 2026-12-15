using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Xna.Framework.Design
{
	// Token: 0x020000FA RID: 250
	public class MatrixConverter : MathTypeConverter
	{
		// Token: 0x060016C4 RID: 5828 RVA: 0x00037E64 File Offset: 0x00036064
		public MatrixConverter()
		{
			this.supportStringConvert = false;
		}

		// Token: 0x060016C5 RID: 5829 RVA: 0x00037E73 File Offset: 0x00036073
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060016C6 RID: 5830 RVA: 0x00037E80 File Offset: 0x00036080
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			return new Matrix((float)propertyValues["M11"], (float)propertyValues["M12"], (float)propertyValues["M13"], (float)propertyValues["M14"], (float)propertyValues["M21"], (float)propertyValues["M22"], (float)propertyValues["M23"], (float)propertyValues["M24"], (float)propertyValues["M31"], (float)propertyValues["M32"], (float)propertyValues["M33"], (float)propertyValues["M34"], (float)propertyValues["M41"], (float)propertyValues["M42"], (float)propertyValues["M43"], (float)propertyValues["M44"]);
		}
	}
}
