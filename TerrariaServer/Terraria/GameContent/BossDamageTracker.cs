using System;
using Terraria.Localization;

namespace Terraria.GameContent
{
	// Token: 0x020004D0 RID: 1232
	public class BossDamageTracker : NPCDamageTracker
	{
		// Token: 0x06002E6C RID: 11884 RVA: 0x005AE523 File Offset: 0x005AC723
		public BossDamageTracker(int type, NPCDamageTracker.CustomDefinition definition)
		{
			if (definition != null && definition.NPCTypes != null)
			{
				type = definition.NPCTypes[0];
			}
			this._type = type;
			this._overrides = definition;
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06002E6D RID: 11885 RVA: 0x005AE552 File Offset: 0x005AC752
		public override LocalizedText Name
		{
			get
			{
				if (this._overrides == null || this._overrides.Name == null)
				{
					return Lang.GetNPCName(this._type);
				}
				return this._overrides.Name;
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06002E6E RID: 11886 RVA: 0x005AE580 File Offset: 0x005AC780
		public override LocalizedText KillTimeMessage
		{
			get
			{
				return Language.GetText(this._killed ? "BossDamageCommand.KillTime" : "BossDamageCommand.KillTimeEscaped");
			}
		}

		// Token: 0x06002E6F RID: 11887 RVA: 0x005AE59C File Offset: 0x005AC79C
		protected override bool IncludeDamageFor(NPC npc)
		{
			if (NPCDamageTracker.BossTypeForMob[npc.type] == this._type)
			{
				return true;
			}
			if (this._overrides == null || this._overrides.NPCTypes == null)
			{
				return npc.type == this._type;
			}
			return this._overrides.NPCTypes.Contains(npc.type);
		}

		// Token: 0x06002E70 RID: 11888 RVA: 0x005AE5F9 File Offset: 0x005AC7F9
		protected override void CheckActive()
		{
			if (!this.IsActive())
			{
				base.Stop();
			}
		}

		// Token: 0x06002E71 RID: 11889 RVA: 0x005AE60C File Offset: 0x005AC80C
		private bool IsActive()
		{
			if (this._overrides != null && this._overrides.NPCTypes != null)
			{
				foreach (int num in this._overrides.NPCTypes)
				{
					if (NPC.npcsFoundForCheckActive[num])
					{
						return true;
					}
				}
				return false;
			}
			return NPC.npcsFoundForCheckActive[this._type];
		}

		// Token: 0x06002E72 RID: 11890 RVA: 0x005AE690 File Offset: 0x005AC890
		protected override void OnBossKilled(NPC npc)
		{
			this._killed = true;
		}

		// Token: 0x04005F06 RID: 24326
		private readonly int _type;

		// Token: 0x04005F07 RID: 24327
		private readonly NPCDamageTracker.CustomDefinition _overrides;

		// Token: 0x04005F08 RID: 24328
		private bool _killed;
	}
}
