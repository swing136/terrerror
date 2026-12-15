using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;

namespace Microsoft.Xna.Framework.Design
{
	// Token: 0x020000FF RID: 255
	public class RectangleConverter : MathTypeConverter
	{
		// Token: 0x060016D6 RID: 5846 RVA: 0x0003828A File Offset: 0x0003648A
		public RectangleConverter()
		{
			this.supportStringConvert = false;
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x00038299 File Offset: 0x00036499
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060016D8 RID: 5848 RVA: 0x000382A8 File Offset: 0x000364A8
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			return new Rectangle((int)propertyValues["X"], (int)propertyValues["Y"], (int)propertyValues["Width"], (int)propertyValues["Height"]);
		}
	}
}
