using System;

namespace Microsoft.Xna.Framework
{
	// Token: 0x02000031 RID: 49
	public class PreparingDeviceSettingsEventArgs : EventArgs
	{
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x00018F19 File Offset: 0x00017119
		// (set) Token: 0x06000CE8 RID: 3304 RVA: 0x00018F21 File Offset: 0x00017121
		public GraphicsDeviceInformation GraphicsDeviceInformation { get; private set; }

		// Token: 0x06000CE9 RID: 3305 RVA: 0x00018F2A File Offset: 0x0001712A
		public PreparingDeviceSettingsEventArgs(GraphicsDeviceInformation graphicsDeviceInformation)
		{
			this.GraphicsDeviceInformation = graphicsDeviceInformation;
		}
	}
}
