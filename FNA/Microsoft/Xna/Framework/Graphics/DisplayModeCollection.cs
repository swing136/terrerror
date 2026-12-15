using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x0200007E RID: 126
	public class DisplayModeCollection : IEnumerable<DisplayMode>, IEnumerable
	{
		// Token: 0x170001F5 RID: 501
		public IEnumerable<DisplayMode> this[SurfaceFormat format]
		{
			get
			{
				List<DisplayMode> list = new List<DisplayMode>();
				foreach (DisplayMode displayMode in this.modes)
				{
					if (displayMode.Format == format)
					{
						list.Add(displayMode);
					}
				}
				return list;
			}
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x00024F30 File Offset: 0x00023130
		internal DisplayModeCollection(List<DisplayMode> setmodes)
		{
			this.modes = setmodes;
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x00024F3F File Offset: 0x0002313F
		public IEnumerator<DisplayMode> GetEnumerator()
		{
			return this.modes.GetEnumerator();
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x00024F51 File Offset: 0x00023151
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.modes.GetEnumerator();
		}

		// Token: 0x040007CF RID: 1999
		private readonly List<DisplayMode> modes;
	}
}
