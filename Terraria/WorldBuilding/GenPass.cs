using System;
using Terraria.IO;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001C3 RID: 451
	public abstract class GenPass : GenBase
	{
		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06001D73 RID: 7539 RVA: 0x00528649 File Offset: 0x00526849
		// (set) Token: 0x06001D74 RID: 7540 RVA: 0x00528651 File Offset: 0x00526851
		public bool Enabled { get; private set; }

		// Token: 0x06001D75 RID: 7541 RVA: 0x0052865A File Offset: 0x0052685A
		public void Disable()
		{
			this.Enabled = false;
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x00528663 File Offset: 0x00526863
		internal void Enable()
		{
			this.Enabled = true;
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x0052866C File Offset: 0x0052686C
		public GenPass(string name, double loadWeight)
		{
			this.Name = name;
			this.Weight = loadWeight;
			this.Enabled = true;
		}

		// Token: 0x06001D78 RID: 7544
		protected abstract void ApplyPass(GenerationProgress progress, GameConfiguration configuration);

		// Token: 0x06001D79 RID: 7545 RVA: 0x00528689 File Offset: 0x00526889
		public void Apply(GenerationProgress progress, GameConfiguration configuration)
		{
			this.ApplyPass(progress, configuration);
		}

		// Token: 0x040017EC RID: 6124
		public string Name;

		// Token: 0x040017ED RID: 6125
		public double Weight;
	}
}
