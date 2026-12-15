using System;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework
{
	// Token: 0x02000024 RID: 36
	public class GraphicsDeviceInformation
	{
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x00013A43 File Offset: 0x00011C43
		// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x00013A4B File Offset: 0x00011C4B
		public GraphicsAdapter Adapter { get; set; }

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x00013A54 File Offset: 0x00011C54
		// (set) Token: 0x06000BFA RID: 3066 RVA: 0x00013A5C File Offset: 0x00011C5C
		public GraphicsProfile GraphicsProfile { get; set; }

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000BFB RID: 3067 RVA: 0x00013A65 File Offset: 0x00011C65
		// (set) Token: 0x06000BFC RID: 3068 RVA: 0x00013A6D File Offset: 0x00011C6D
		public PresentationParameters PresentationParameters { get; set; }

		// Token: 0x06000BFD RID: 3069 RVA: 0x00013A76 File Offset: 0x00011C76
		public GraphicsDeviceInformation Clone()
		{
			return new GraphicsDeviceInformation
			{
				Adapter = this.Adapter,
				GraphicsProfile = this.GraphicsProfile,
				PresentationParameters = this.PresentationParameters.Clone()
			};
		}
	}
}
