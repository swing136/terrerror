using System;
using System.Linq;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000104 RID: 260
	public class WorldSeedOption_Normal : AWorldGenerationOption
	{
		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06001828 RID: 6184 RVA: 0x004F1B67 File Offset: 0x004EFD67
		protected override string KeyName
		{
			get
			{
				return "Seed_Normal";
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06001829 RID: 6185 RVA: 0x00323B1B File Offset: 0x00321D1B
		public override string ServerConfigName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600182A RID: 6186 RVA: 0x004F1B6E File Offset: 0x004EFD6E
		public WorldSeedOption_Normal()
		{
			base.SpecialSeedNames = new string[0];
			base.SpecialSeedValues = new int[0];
			AWorldGenerationOption.OnOptionStateChanged += this.UpdateDependentState;
		}

		// Token: 0x0600182B RID: 6187 RVA: 0x004F1B9F File Offset: 0x004EFD9F
		private void UpdateDependentState(AWorldGenerationOption changed)
		{
			base.Enabled = WorldGenerationOptions.Options.All((AWorldGenerationOption x) => x == this || !x.Enabled);
		}

		// Token: 0x0600182C RID: 6188 RVA: 0x004F1BC0 File Offset: 0x004EFDC0
		protected override void OnEnabledStateChanged()
		{
			if (!base.Enabled)
			{
				return;
			}
			foreach (AWorldGenerationOption aworldGenerationOption in WorldGenerationOptions.Options)
			{
				if (aworldGenerationOption != this)
				{
					aworldGenerationOption.Enabled = false;
				}
			}
		}
	}
}
