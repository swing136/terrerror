using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.ID;
using Terraria.UI;
using Terraria.UI.Chat;

namespace Terraria.GameContent.UI.Chat
{
	// Token: 0x020006C4 RID: 1732
	public class ItemTagHandler : ITagHandler
	{
		// Token: 0x06003C6B RID: 15467 RVA: 0x00620C04 File Offset: 0x0061EE04
		TextSnippet ITagHandler.Parse(string text, Color baseColor, string options)
		{
			Item item = new Item();
			int type;
			if (int.TryParse(text, out type))
			{
				item.SetDefaults(type, null);
			}
			if (item.type <= 0)
			{
				return new TextSnippet(text);
			}
			item.stack = 1;
			if (options != null)
			{
				string[] array = options.Split(new char[]
				{
					','
				});
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].Length != 0)
					{
						char c = array[i][0];
						int value2;
						if (c != 'p')
						{
							int value;
							if ((c == 's' || c == 'x') && int.TryParse(array[i].Substring(1), out value))
							{
								item.stack = Utils.Clamp<int>(value, 1, item.maxStack);
							}
						}
						else if (int.TryParse(array[i].Substring(1), out value2))
						{
							item.Prefix((int)((byte)Utils.Clamp<int>(value2, 0, PrefixID.Count)));
						}
					}
				}
			}
			return new ItemTagHandler.ItemSnippet(item);
		}

		// Token: 0x06003C6C RID: 15468 RVA: 0x00620CE4 File Offset: 0x0061EEE4
		public static string GenerateTag(Item I)
		{
			string text = "[i";
			bool flag = false;
			if (I.prefix != 0)
			{
				text = text + (flag ? ",p" : "/p") + I.prefix;
				flag = true;
			}
			if (I.stack != 1)
			{
				text = text + (flag ? ",s" : "/s") + I.stack;
			}
			return string.Concat(new object[]
			{
				text,
				":",
				I.type,
				"]"
			});
		}

		// Token: 0x020006C5 RID: 1733
		private class ItemSnippet : TextSnippet
		{
			// Token: 0x06003C6E RID: 15470 RVA: 0x00620D80 File Offset: 0x0061EF80
			public ItemSnippet(Item item) : base("")
			{
				this._item = item;
				this.Color = ItemRarity.GetColor(item.rare);
				string str = "";
				if (item.stack > 1)
				{
					str = " (" + item.stack + ")";
				}
				this.Text = "[" + item.AffixName() + str + "]";
				this.CheckForHover = true;
				this.DeleteWhole = true;
			}

			// Token: 0x06003C6F RID: 15471 RVA: 0x00620E04 File Offset: 0x0061F004
			public override void OnHover()
			{
				Main.HoverItem = this._item.Clone();
				Main.instance.MouseText(this._item.Name, this._item.rare, 0, -1, -1, -1, -1, 0);
			}

			// Token: 0x06003C70 RID: 15472 RVA: 0x00620E48 File Offset: 0x0061F048
			public override bool UniqueDraw(bool justCheckingString, out Vector2 size, SpriteBatch spriteBatch, Vector2 position = default(Vector2), Color color = default(Color), float scale = 1f)
			{
				if (Main.netMode != 2 && !Main.dedServ)
				{
					Main.instance.LoadItem(this._item.type);
				}
				scale *= 0.75f;
				if (!justCheckingString && color != Color.Black)
				{
					float inventoryScale = Main.inventoryScale;
					Main.inventoryScale = scale;
					ItemSlot.Draw(spriteBatch, ref this._item, 14, position - new Vector2(10f) * Main.inventoryScale, Color.White);
					Main.inventoryScale = inventoryScale;
				}
				size = new Vector2(32f) * scale;
				return true;
			}

			// Token: 0x04006AE1 RID: 27361
			private Item _item;
		}
	}
}
