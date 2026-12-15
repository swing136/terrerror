using System;

namespace Microsoft.Xna.Framework
{
	// Token: 0x02000020 RID: 32
	public class GameComponentCollectionEventArgs : EventArgs
	{
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x000136D0 File Offset: 0x000118D0
		// (set) Token: 0x06000BCB RID: 3019 RVA: 0x000136D8 File Offset: 0x000118D8
		public IGameComponent GameComponent { get; private set; }

		// Token: 0x06000BCC RID: 3020 RVA: 0x000136E1 File Offset: 0x000118E1
		public GameComponentCollectionEventArgs(IGameComponent gameComponent)
		{
			this.GameComponent = gameComponent;
		}
	}
}
