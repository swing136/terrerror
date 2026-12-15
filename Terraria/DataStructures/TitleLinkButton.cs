using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.OS;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.Localization;

namespace Terraria.DataStructures
{
	// Token: 0x02000AD7 RID: 2775
	public class TitleLinkButton
	{
		// Token: 0x06005011 RID: 20497 RVA: 0x006D7680 File Offset: 0x006D5880
		public void Draw(SpriteBatch spriteBatch, Vector2 anchorPosition)
		{
			Rectangle r = this.Image.Frame(1, 1, 0, 0, 0, 0);
			if (this.FrameWhenNotSelected != null)
			{
				r = this.FrameWhenNotSelected.Value;
			}
			Vector2 vector = r.Size();
			Vector2 vector2 = anchorPosition - vector / 2f;
			bool flag = false;
			if (Main.MouseScreen.Between(vector2, vector2 + vector))
			{
				Main.LocalPlayer.mouseInterface = true;
				flag = true;
				this.DrawTooltip();
				this.TryClicking();
			}
			Rectangle? rectangle = flag ? this.FrameWehnSelected : this.FrameWhenNotSelected;
			Rectangle rectangle2 = this.Image.Frame(1, 1, 0, 0, 0, 0);
			if (rectangle != null)
			{
				rectangle2 = rectangle.Value;
			}
			Texture2D value = this.Image.Value;
			spriteBatch.Draw(value, anchorPosition, new Rectangle?(rectangle2), Color.White, 0f, rectangle2.Size() / 2f, 1f, SpriteEffects.None, 0f);
		}

		// Token: 0x06005012 RID: 20498 RVA: 0x006D777C File Offset: 0x006D597C
		private void DrawTooltip()
		{
			Item fakeItem = TitleLinkButton._fakeItem;
			fakeItem.SetDefaults(0, null);
			string textValue = Language.GetTextValue(this.TooltipTextKey);
			fakeItem.SetNameOverride(textValue);
			fakeItem.type = 1;
			fakeItem.scale = 0f;
			fakeItem.rare = 8;
			fakeItem.value = -1;
			Main.HoverItem = TitleLinkButton._fakeItem;
			Main.instance.MouseText("", 0, 0, -1, -1, -1, -1, 0);
			Main.mouseText = true;
		}

		// Token: 0x06005013 RID: 20499 RVA: 0x006D77EE File Offset: 0x006D59EE
		private void TryClicking()
		{
			if (PlayerInput.IgnoreMouseInterface)
			{
				return;
			}
			if (!Main.mouseLeft || !Main.mouseLeftRelease)
			{
				return;
			}
			SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
			Main.mouseLeftRelease = false;
			this.OpenLink();
		}

		// Token: 0x06005014 RID: 20500 RVA: 0x006D7828 File Offset: 0x006D5A28
		private void OpenLink()
		{
			try
			{
				Platform.Get<IPathService>().OpenURL(this.LinkUrl);
			}
			catch
			{
				Console.WriteLine("Failed to open link?!");
			}
		}

		// Token: 0x0400775A RID: 30554
		private static Item _fakeItem = new Item();

		// Token: 0x0400775B RID: 30555
		public string TooltipTextKey;

		// Token: 0x0400775C RID: 30556
		public string LinkUrl;

		// Token: 0x0400775D RID: 30557
		public Asset<Texture2D> Image;

		// Token: 0x0400775E RID: 30558
		public Rectangle? FrameWhenNotSelected;

		// Token: 0x0400775F RID: 30559
		public Rectangle? FrameWehnSelected;
	}
}
