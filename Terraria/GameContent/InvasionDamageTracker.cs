using System;
using System.Collections.Generic;
using Terraria.Localization;

namespace Terraria.GameContent
{
	// Token: 0x020004E1 RID: 1249
	public class InvasionDamageTracker : NPCDamageTracker
	{
		// Token: 0x06002E86 RID: 11910 RVA: 0x005B06B5 File Offset: 0x005AE8B5
		public InvasionDamageTracker(int invasionGroup, LocalizedText name = null)
		{
			this._invasionGroup = invasionGroup;
			this._name = ((name != null) ? name : Language.GetText(InvasionDamageTracker.VanillaInvasionNameKeys[invasionGroup]));
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06002E87 RID: 11911 RVA: 0x005B06E0 File Offset: 0x005AE8E0
		public override LocalizedText Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06002E88 RID: 11912 RVA: 0x0007EC93 File Offset: 0x0007CE93
		public override LocalizedText KillTimeMessage
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06002E89 RID: 11913 RVA: 0x005B06E8 File Offset: 0x005AE8E8
		protected override bool IncludeDamageFor(NPC npc)
		{
			return NPC.GetNPCInvasionGroup(npc.type) == this._invasionGroup;
		}

		// Token: 0x06002E8A RID: 11914 RVA: 0x005B06FD File Offset: 0x005AE8FD
		protected override void CheckActive()
		{
			if (!this.IsActive())
			{
				base.Stop();
			}
		}

		// Token: 0x06002E8B RID: 11915 RVA: 0x005B070D File Offset: 0x005AE90D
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

		// Token: 0x04005F7D RID: 24445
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

		// Token: 0x04005F7E RID: 24446
		private readonly int _invasionGroup;

		// Token: 0x04005F7F RID: 24447
		private readonly LocalizedText _name;
	}
}
