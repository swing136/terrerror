using System;
using Terraria.IO;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000161 RID: 353
	public abstract class GenPass : GenBase
	{
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06001911 RID: 6417 RVA: 0x004F3CED File Offset: 0x004F1EED
		// (set) Token: 0x06001912 RID: 6418 RVA: 0x004F3CF5 File Offset: 0x004F1EF5
		public bool Enabled { get; private set; }

		// Token: 0x06001913 RID: 6419 RVA: 0x004F3CFE File Offset: 0x004F1EFE
		public void Disable()
		{
			this.Enabled = false;
		}

		// Token: 0x06001914 RID: 6420 RVA: 0x004F3D07 File Offset: 0x004F1F07
		internal void Enable()
		{
			this.Enabled = true;
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x004F3D10 File Offset: 0x004F1F10
		public GenPass(string name, double loadWeight)
		{
			this.Name = name;
			this.Weight = loadWeight;
			this.Enabled = true;
		}

		// Token: 0x06001916 RID: 6422
		protected abstract void ApplyPass(GenerationProgress progress, GameConfiguration configuration);

		// Token: 0x06001917 RID: 6423 RVA: 0x004F3D2D File Offset: 0x004F1F2D
		public void Apply(GenerationProgress progress, GameConfiguration configuration)
		{
			this.ApplyPass(progress, configuration);
		}

		// Token: 0x04001507 RID: 5383
		public string Name;

		// Token: 0x04001508 RID: 5384
		public double Weight;
	}
}
