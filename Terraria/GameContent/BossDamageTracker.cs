using System;
using Terraria.Localization;

namespace Terraria.GameContent
{
	// Token: 0x020004E0 RID: 1248
	public class BossDamageTracker : NPCDamageTracker
	{
		// Token: 0x06002E7F RID: 11903 RVA: 0x005B053F File Offset: 0x005AE73F
		public BossDamageTracker(int type, NPCDamageTracker.CustomDefinition definition)
		{
			if (definition != null && definition.NPCTypes != null)
			{
				type = definition.NPCTypes[0];
			}
			this._type = type;
			this._overrides = definition;
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06002E80 RID: 11904 RVA: 0x005B056E File Offset: 0x005AE76E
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

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06002E81 RID: 11905 RVA: 0x005B059C File Offset: 0x005AE79C
		public override LocalizedText KillTimeMessage
		{
			get
			{
				return Language.GetText(this._killed ? "BossDamageCommand.KillTime" : "BossDamageCommand.KillTimeEscaped");
			}
		}

		// Token: 0x06002E82 RID: 11906 RVA: 0x005B05B8 File Offset: 0x005AE7B8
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

		// Token: 0x06002E83 RID: 11907 RVA: 0x005B0615 File Offset: 0x005AE815
		protected override void CheckActive()
		{
			if (!this.IsActive())
			{
				base.Stop();
			}
		}

		// Token: 0x06002E84 RID: 11908 RVA: 0x005B0628 File Offset: 0x005AE828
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

		// Token: 0x06002E85 RID: 11909 RVA: 0x005B06AC File Offset: 0x005AE8AC
		protected override void OnBossKilled(NPC npc)
		{
			this._killed = true;
		}

		// Token: 0x04005F7A RID: 24442
		private readonly int _type;

		// Token: 0x04005F7B RID: 24443
		private readonly NPCDamageTracker.CustomDefinition _overrides;

		// Token: 0x04005F7C RID: 24444
		private bool _killed;
	}
}
