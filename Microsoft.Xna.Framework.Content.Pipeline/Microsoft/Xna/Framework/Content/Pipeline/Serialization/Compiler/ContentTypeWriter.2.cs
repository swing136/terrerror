using System;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline.Serialization.Compiler
{
	// Token: 0x02000120 RID: 288
	public abstract class ContentTypeWriter<T> : ContentTypeWriter
	{
		// Token: 0x06000731 RID: 1841 RVA: 0x00025510 File Offset: 0x00024910
		protected ContentTypeWriter() : base(typeof(T))
		{
		}

		// Token: 0x06000732 RID: 1842
		protected internal abstract void Write(ContentWriter output, T value);

		// Token: 0x06000733 RID: 1843 RVA: 0x00025530 File Offset: 0x00024930
		protected internal override void Write(ContentWriter output, object value)
		{
			this.Write(output, ContentTypeWriter<T>.CastType(value));
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x0002554C File Offset: 0x0002494C
		private static T CastType(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is T))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.WrongArgumentType, new object[]
				{
					typeof(T),
					value.GetType()
				}));
			}
			return (T)((object)value);
		}
	}
}
