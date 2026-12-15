using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent
{
	// Token: 0x02000515 RID: 1301
	public abstract class NPCInteraction
	{
		// Token: 0x06002FA2 RID: 12194
		public abstract bool Condition();

		// Token: 0x06002FA3 RID: 12195
		public abstract string GetText();

		// Token: 0x06002FA4 RID: 12196
		public abstract void Interact();

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06002FA5 RID: 12197 RVA: 0x001EA4A7 File Offset: 0x001E86A7
		public virtual bool ShowExclamation
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002FA6 RID: 12198 RVA: 0x005B8366 File Offset: 0x005B6566
		public virtual bool TryAddCoins(ref Color chatColor, out int coinValue)
		{
			coinValue = 0;
			return false;
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06002FA7 RID: 12199 RVA: 0x005B836C File Offset: 0x005B656C
		public Player LocalPlayer
		{
			get
			{
				return Main.LocalPlayer;
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06002FA8 RID: 12200 RVA: 0x005B8373 File Offset: 0x005B6573
		public NPC TalkNPC
		{
			get
			{
				return Main.npc[this.LocalPlayer.talkNPC];
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06002FA9 RID: 12201 RVA: 0x005B8386 File Offset: 0x005B6586
		public int TalkNPCType
		{
			get
			{
				if (this.LocalPlayer.talkNPC == -1)
				{
					return 0;
				}
				return this.TalkNPC.type;
			}
		}
	}
}
