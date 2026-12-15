using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent
{
	// Token: 0x02000518 RID: 1304
	public abstract class NPCInteraction
	{
		// Token: 0x06002FE8 RID: 12264
		public abstract bool Condition();

		// Token: 0x06002FE9 RID: 12265
		public abstract string GetText();

		// Token: 0x06002FEA RID: 12266
		public abstract void Interact();

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06002FEB RID: 12267 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public virtual bool ShowExclamation
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002FEC RID: 12268 RVA: 0x005B7725 File Offset: 0x005B5925
		public virtual bool TryAddCoins(ref Color chatColor, out int coinValue)
		{
			coinValue = 0;
			return false;
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06002FED RID: 12269 RVA: 0x005B772B File Offset: 0x005B592B
		public Player LocalPlayer
		{
			get
			{
				return Main.LocalPlayer;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06002FEE RID: 12270 RVA: 0x005B7732 File Offset: 0x005B5932
		public NPC TalkNPC
		{
			get
			{
				return Main.npc[this.LocalPlayer.talkNPC];
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06002FEF RID: 12271 RVA: 0x005B7745 File Offset: 0x005B5945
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
