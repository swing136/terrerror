using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Terraria.ID;

namespace Terraria.GameContent.Creative
{
	// Token: 0x020006C8 RID: 1736
	public class CreativeItemSacrificesCatalog
	{
		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x060037A3 RID: 14243 RVA: 0x005EC6A2 File Offset: 0x005EA8A2
		public Dictionary<int, int> SacrificeCountNeededByItemId
		{
			get
			{
				return this._sacrificeCountNeededByItemId;
			}
		}

		// Token: 0x060037A4 RID: 14244 RVA: 0x005EC6AC File Offset: 0x005EA8AC
		public void Initialize()
		{
			this._sacrificeCountNeededByItemId.Clear();
			foreach (string text in Regex.Split(Utils.ReadEmbeddedResource("Terraria.GameContent.Creative.Content.Sacrifices.tsv"), "\r\n|\r|\n"))
			{
				if (!text.StartsWith("//"))
				{
					string[] array2 = text.Split(new char[]
					{
						'\t'
					});
					int key;
					if (array2.Length >= 3 && ItemID.Search.TryGetId(array2[0], out key))
					{
						int value = 0;
						bool flag = false;
						string text2 = array2[1].ToLower();
						uint num = <PrivateImplementationDetails>.ComputeStringHash(text2);
						if (num <= 3876335077U)
						{
							if (num <= 3792446982U)
							{
								if (num <= 3758891744U)
								{
									if (num != 2166136261U)
									{
										if (num != 3758891744U)
										{
											goto IL_352;
										}
										if (!(text2 == "e"))
										{
											goto IL_352;
										}
										flag = true;
										goto IL_36C;
									}
									else
									{
										if (text2 == null)
										{
											goto IL_352;
										}
										if (text2.Length != 0)
										{
											goto IL_352;
										}
									}
								}
								else if (num != 3775669363U)
								{
									if (num != 3792446982U)
									{
										goto IL_352;
									}
									if (!(text2 == "g"))
									{
										goto IL_352;
									}
									value = 3;
									goto IL_36C;
								}
								else
								{
									if (!(text2 == "d"))
									{
										goto IL_352;
									}
									value = 1;
									goto IL_36C;
								}
							}
							else if (num <= 3826002220U)
							{
								if (num != 3809224601U)
								{
									if (num != 3826002220U)
									{
										goto IL_352;
									}
									if (!(text2 == "a"))
									{
										goto IL_352;
									}
								}
								else
								{
									if (!(text2 == "f"))
									{
										goto IL_352;
									}
									value = 2;
									goto IL_36C;
								}
							}
							else if (num != 3859557458U)
							{
								if (num != 3876335077U)
								{
									goto IL_352;
								}
								if (!(text2 == "b"))
								{
									goto IL_352;
								}
								value = 25;
								goto IL_36C;
							}
							else
							{
								if (!(text2 == "c"))
								{
									goto IL_352;
								}
								value = 5;
								goto IL_36C;
							}
							value = 50;
						}
						else if (num <= 3943445553U)
						{
							if (num <= 3909890315U)
							{
								if (num != 3893112696U)
								{
									if (num != 3909890315U)
									{
										goto IL_352;
									}
									if (!(text2 == "l"))
									{
										goto IL_352;
									}
									value = 100;
								}
								else
								{
									if (!(text2 == "m"))
									{
										goto IL_352;
									}
									value = 200;
								}
							}
							else if (num != 3926667934U)
							{
								if (num != 3943445553U)
								{
									goto IL_352;
								}
								if (!(text2 == "n"))
								{
									goto IL_352;
								}
								value = 20;
							}
							else
							{
								if (!(text2 == "o"))
								{
									goto IL_352;
								}
								value = 400;
							}
						}
						else if (num <= 3977000791U)
						{
							if (num != 3960223172U)
							{
								if (num != 3977000791U)
								{
									goto IL_352;
								}
								if (!(text2 == "h"))
								{
									goto IL_352;
								}
								value = 10;
							}
							else
							{
								if (!(text2 == "i"))
								{
									goto IL_352;
								}
								value = 15;
							}
						}
						else if (num != 3993778410U)
						{
							if (num != 4010556029U)
							{
								goto IL_352;
							}
							if (!(text2 == "j"))
							{
								goto IL_352;
							}
							value = 30;
						}
						else
						{
							if (!(text2 == "k"))
							{
								goto IL_352;
							}
							value = 99;
						}
						IL_36C:
						if (!flag)
						{
							this._sacrificeCountNeededByItemId[key] = value;
							goto IL_37F;
						}
						goto IL_37F;
						IL_352:
						throw new Exception("There is no category for this item: " + array2[0] + ", category: " + text2);
					}
				}
				IL_37F:;
			}
		}

		// Token: 0x060037A5 RID: 14245 RVA: 0x005ECA48 File Offset: 0x005EAC48
		public bool TryGetSacrificeCountCapToUnlockInfiniteItems(int itemId, out int amountNeeded)
		{
			int num;
			if (ContentSamples.CreativeResearchItemPersistentIdOverride.TryGetValue(itemId, out num))
			{
				itemId = num;
			}
			return this._sacrificeCountNeededByItemId.TryGetValue(itemId, out amountNeeded);
		}

		// Token: 0x040065B7 RID: 26039
		public static CreativeItemSacrificesCatalog Instance = new CreativeItemSacrificesCatalog();

		// Token: 0x040065B8 RID: 26040
		private Dictionary<int, int> _sacrificeCountNeededByItemId = new Dictionary<int, int>();
	}
}
