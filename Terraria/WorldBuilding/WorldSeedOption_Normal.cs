using System;
using System.Linq;

namespace Terraria.WorldBuilding
{
	// Token: 0x02000166 RID: 358
	public class WorldSeedOption_Normal : AWorldGenerationOption
	{
		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06001C8A RID: 7306 RVA: 0x005264C3 File Offset: 0x005246C3
		protected override string KeyName
		{
			get
			{
				return "Seed_Normal";
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06001C8B RID: 7307 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public override string ServerConfigName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x005264CA File Offset: 0x005246CA
		public WorldSeedOption_Normal()
		{
			base.SpecialSeedNames = new string[0];
			base.SpecialSeedValues = new int[0];
			AWorldGenerationOption.OnOptionStateChanged += this.UpdateDependentState;
		}

		// Token: 0x06001C8D RID: 7309 RVA: 0x005264FB File Offset: 0x005246FB
		private void UpdateDependentState(AWorldGenerationOption changed)
		{
			base.Enabled = WorldGenerationOptions.Options.All((AWorldGenerationOption x) => x == this || !x.Enabled);
		}

		// Token: 0x06001C8E RID: 7310 RVA: 0x0052651C File Offset: 0x0052471C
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
