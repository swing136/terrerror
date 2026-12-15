using System;
using System.Diagnostics.CodeAnalysis;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x02000090 RID: 144
	[AttributeUsage(AttributeTargets.Class)]
	[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes")]
	[Serializable]
	public class ContentProcessorAttribute : Attribute
	{
		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060002DA RID: 730 RVA: 0x00012A10 File Offset: 0x00011E10
		// (set) Token: 0x060002DB RID: 731 RVA: 0x00012A24 File Offset: 0x00011E24
		public virtual string DisplayName
		{
			get
			{
				return this.displayName;
			}
			set
			{
				this.displayName = value;
			}
		}

		// Token: 0x040001CD RID: 461
		private string displayName;
	}
}
