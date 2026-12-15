using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000033 RID: 51
	internal struct EffectStateEntry
	{
		// Token: 0x06000096 RID: 150 RVA: 0x00002370 File Offset: 0x00001770
		public EffectStateEntry(string name, EffectStateCategory category, int windowsState, int xBox360State)
		{
			this.Name = name;
			this.Category = category;
			this.WindowsState = windowsState;
			this.XBox360State = xBox360State;
		}

		// Token: 0x0400008A RID: 138
		public string Name;

		// Token: 0x0400008B RID: 139
		public EffectStateCategory Category;

		// Token: 0x0400008C RID: 140
		public int WindowsState;

		// Token: 0x0400008D RID: 141
		public int XBox360State;
	}
}
