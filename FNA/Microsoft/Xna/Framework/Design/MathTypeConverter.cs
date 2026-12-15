using System;
using System.ComponentModel;

namespace Microsoft.Xna.Framework.Design
{
	// Token: 0x020000F9 RID: 249
	public class MathTypeConverter : ExpandableObjectConverter
	{
		// Token: 0x060016BE RID: 5822 RVA: 0x00037DFB File Offset: 0x00035FFB
		public MathTypeConverter()
		{
			this.supportStringConvert = true;
		}

		// Token: 0x060016BF RID: 5823 RVA: 0x00037E0A File Offset: 0x0003600A
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return (this.supportStringConvert && sourceType == typeof(string)) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060016C0 RID: 5824 RVA: 0x00037E30 File Offset: 0x00036030
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return (this.supportStringConvert && destinationType == typeof(string)) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x060016C1 RID: 5825 RVA: 0x00037E56 File Offset: 0x00036056
		public override bool GetCreateInstanceSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060016C2 RID: 5826 RVA: 0x00037E59 File Offset: 0x00036059
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			return this.propertyDescriptions;
		}

		// Token: 0x060016C3 RID: 5827 RVA: 0x00037E61 File Offset: 0x00036061
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x04000A9C RID: 2716
		protected PropertyDescriptorCollection propertyDescriptions;

		// Token: 0x04000A9D RID: 2717
		protected bool supportStringConvert;
	}
}
