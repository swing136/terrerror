using System;
using System.Collections.Generic;
using Terraria.ID;

namespace Terraria.GameContent.ItemDropRules
{
	// Token: 0x020007CB RID: 1995
	public class SlimeBodyItemDropRule : IItemDropRule
	{
		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x060040F7 RID: 16631 RVA: 0x006405DC File Offset: 0x0063E7DC
		// (set) Token: 0x060040F8 RID: 16632 RVA: 0x006405E4 File Offset: 0x0063E7E4
		public List<IItemDropRuleChainAttempt> ChainedRules { get; private set; }

		// Token: 0x060040F9 RID: 16633 RVA: 0x006405ED File Offset: 0x0063E7ED
		public SlimeBodyItemDropRule()
		{
			this.ChainedRules = new List<IItemDropRuleChainAttempt>();
		}

		// Token: 0x060040FA RID: 16634 RVA: 0x00640600 File Offset: 0x0063E800
		public bool CanDrop(DropAttemptInfo info)
		{
			return NPCID.Sets.SlimeCanContainItems[info.npc.type] && info.npc.ai[1] > 0f && info.npc.ai[1] < (float)ItemID.Count;
		}

		// Token: 0x060040FB RID: 16635 RVA: 0x00640640 File Offset: 0x0063E840
		public ItemDropAttemptResult TryDroppingItem(DropAttemptInfo info)
		{
			int itemId = (int)info.npc.ai[1];
			int minValue;
			int num;
			this.GetDropInfo(itemId, out minValue, out num);
			CommonCode.DropItemFromNPC(info.npc, itemId, info.rng.Next(minValue, num + 1), false);
			return new ItemDropAttemptResult
			{
				State = ItemDropAttemptResultState.Success
			};
		}

		// Token: 0x060040FC RID: 16636 RVA: 0x00640694 File Offset: 0x0063E894
		public void GetDropInfo(int itemId, out int amountDroppedMinimum, out int amountDroppedMaximum)
		{
			amountDroppedMinimum = 1;
			amountDroppedMaximum = 1;
			if (itemId <= 751)
			{
				if (itemId <= 166)
				{
					if (itemId <= 73)
					{
						switch (itemId)
						{
						case 2:
						case 3:
						case 9:
							goto IL_1B7;
						case 4:
						case 5:
						case 6:
						case 7:
						case 10:
							return;
						case 8:
							amountDroppedMinimum = 5;
							amountDroppedMaximum = 10;
							return;
						case 11:
						case 12:
						case 13:
						case 14:
							break;
						default:
							switch (itemId)
							{
							case 71:
								amountDroppedMinimum = 50;
								amountDroppedMaximum = 99;
								return;
							case 72:
								amountDroppedMinimum = 20;
								amountDroppedMaximum = 99;
								return;
							case 73:
								amountDroppedMinimum = 1;
								amountDroppedMaximum = 2;
								return;
							default:
								return;
							}
							break;
						}
					}
					else
					{
						if (itemId == 147)
						{
							goto IL_1C0;
						}
						if (itemId == 150)
						{
							goto IL_1B7;
						}
						if (itemId != 166)
						{
							return;
						}
						amountDroppedMinimum = 2;
						amountDroppedMaximum = 6;
						return;
					}
				}
				else if (itemId <= 366)
				{
					if (itemId != 174)
					{
						if (itemId == 314)
						{
							goto IL_1C0;
						}
						if (itemId - 364 > 2)
						{
							return;
						}
					}
				}
				else
				{
					if (itemId == 593)
					{
						goto IL_1B7;
					}
					if (itemId - 699 > 3)
					{
						if (itemId != 751)
						{
							return;
						}
						goto IL_1B7;
					}
				}
			}
			else if (itemId <= 3081)
			{
				if (itemId <= 1106)
				{
					if (itemId == 965)
					{
						amountDroppedMinimum = 20;
						amountDroppedMaximum = 45;
						return;
					}
					if (itemId == 1103)
					{
						goto IL_1B7;
					}
					if (itemId - 1104 > 2)
					{
						return;
					}
				}
				else
				{
					if (itemId - 1124 <= 1 || itemId == 1345)
					{
						goto IL_1C0;
					}
					if (itemId != 3081)
					{
						return;
					}
					goto IL_1B7;
				}
			}
			else if (itemId <= 3610)
			{
				if (itemId == 3086)
				{
					goto IL_1B7;
				}
				if (itemId != 3347)
				{
					if (itemId - 3609 > 1)
					{
						return;
					}
					goto IL_1B7;
				}
			}
			else
			{
				if (itemId - 3736 <= 2)
				{
					goto IL_1C0;
				}
				if (itemId - 4343 <= 1)
				{
					amountDroppedMinimum = 2;
					amountDroppedMaximum = 5;
					return;
				}
				if (itemId != 5395)
				{
					return;
				}
				goto IL_1B7;
			}
			amountDroppedMinimum = 3;
			amountDroppedMaximum = 13;
			return;
			IL_1B7:
			amountDroppedMinimum = 10;
			amountDroppedMaximum = 25;
			return;
			IL_1C0:
			amountDroppedMinimum = 2;
			amountDroppedMaximum = 5;
		}

		// Token: 0x060040FD RID: 16637 RVA: 0x00640867 File Offset: 0x0063EA67
		public void ReportDroprates(List<DropRateInfo> drops, DropRateInfoChainFeed ratesInfo)
		{
			Chains.ReportDroprates(this.ChainedRules, 1f, drops, ratesInfo);
		}
	}
}
