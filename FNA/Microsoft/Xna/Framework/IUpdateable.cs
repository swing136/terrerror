using System;

namespace Microsoft.Xna.Framework
{
	// Token: 0x02000029 RID: 41
	public interface IUpdateable
	{
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000C3D RID: 3133
		bool Enabled { get; }

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000C3E RID: 3134
		int UpdateOrder { get; }

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000C3F RID: 3135
		// (remove) Token: 0x06000C40 RID: 3136
		event EventHandler<EventArgs> EnabledChanged;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000C41 RID: 3137
		// (remove) Token: 0x06000C42 RID: 3138
		event EventHandler<EventArgs> UpdateOrderChanged;

		// Token: 0x06000C43 RID: 3139
		void Update(GameTime gameTime);
	}
}
