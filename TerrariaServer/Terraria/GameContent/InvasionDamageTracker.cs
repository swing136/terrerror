using System;
using System.Collections.Generic;
using Terraria.Localization;

namespace Terraria.GameContent
{
	// Token: 0x020004D1 RID: 1233
	public class InvasionDamageTracker : NPCDamageTracker
	{
		// Token: 0x06002E73 RID: 11891 RVA: 0x005AE699 File Offset: 0x005AC899
		public InvasionDamageTracker(int invasionGroup, LocalizedText name = null)
		{
			this._invasionGroup = invasionGroup;
			this._name = ((name != null) ? name : Language.GetText(InvasionDamageTracker.VanillaInvasionNameKeys[invasionGroup]));
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06002E74 RID: 11892 RVA: 0x005AE6C4 File Offset: 0x005AC8C4
		public override LocalizedText Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06002E75 RID: 11893 RVA: 0x00323B1B File Offset: 0x00321D1B
		public override LocalizedText KillTimeMessage
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06002E76 RID: 11894 RVA: 0x005AE6CC File Offset: 0x005AC8CC
		protected override bool IncludeDamageFor(NPC npc)
		{
			return NPC.GetNPCInvasionGroup(npc.type) == this._invasionGroup;
		}

		// Token: 0x06002E77 RID: 11895 RVA: 0x005AE6E1 File Offset: 0x005AC8E1
		protected override void CheckActive()
		{
			if (!this.IsActive())
			{
				base.Stop();
			}
		}

		// Token: 0x06002E78 RID: 11896 RVA: 0x005AE6F1 File Offset: 0x005AC8F1
		private bool IsActive()
		{
			if (this._invasionGroup == -2)
			{
				return Main.pumpkinMoon;
			}
			if (this._invasionGroup == -1)
			{
				return Main.snowMoon;
			}
			return Main.invasionType == this._invasionGroup;
		}

		// Token: 0x04005F09 RID: 24329
		private static Dictionary<int, string> VanillaInvasionNameKeys = new Dictionary<int, string>
		{
			{
				1,
				"Bestiary_Invasions.Goblins"
			},
			{
				2,
				"Bestiary_Invasions.FrostLegion"
			},
			{
				3,
				"Bestiary_Invasions.Pirates"
			},
			{
				4,
				"Bestiary_Invasions.Martian"
			},
			{
				-2,
				"Bestiary_Invasions.PumpkinMoon"
			},
			{
				-1,
				"Bestiary_Invasions.FrostMoon"
			}
		};

		// Token: 0x04005F0A RID: 24330
		private readonly int _invasionGroup;

		// Token: 0x04005F0B RID: 24331
		private readonly LocalizedText _name;
	}
}
