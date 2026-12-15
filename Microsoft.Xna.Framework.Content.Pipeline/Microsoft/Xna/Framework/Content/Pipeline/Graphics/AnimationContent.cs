using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Graphics
{
	// Token: 0x020000B1 RID: 177
	public class AnimationContent : ContentItem
	{
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00015FC8 File Offset: 0x000153C8
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x00015FDC File Offset: 0x000153DC
		public TimeSpan Duration
		{
			get
			{
				return this.duration;
			}
			set
			{
				this.duration = value;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x00015FF0 File Offset: 0x000153F0
		public AnimationChannelDictionary Channels
		{
			get
			{
				return this.channels;
			}
		}

		// Token: 0x04000242 RID: 578
		private TimeSpan duration;

		// Token: 0x04000243 RID: 579
		private AnimationChannelDictionary channels = new AnimationChannelDictionary();
	}
}
