using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Graphics;
using Terraria.DataStructures;

namespace Terraria.GameContent.UI.ResourceSets
{
	// Token: 0x0200082B RID: 2091
	public class HorizontalBarsPlayerResourcesDisplaySet : IPlayerResourcesDisplaySet, IConfigKeyHolder
	{
		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x0600417F RID: 16767 RVA: 0x0063A538 File Offset: 0x00638738
		// (set) Token: 0x06004180 RID: 16768 RVA: 0x0063A540 File Offset: 0x00638740
		public string NameKey { get; private set; }

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06004181 RID: 16769 RVA: 0x0063A549 File Offset: 0x00638749
		// (set) Token: 0x06004182 RID: 16770 RVA: 0x0063A551 File Offset: 0x00638751
		public string ConfigKey { get; private set; }

		// Token: 0x06004183 RID: 16771 RVA: 0x0063A55C File Offset: 0x0063875C
		public HorizontalBarsPlayerResourcesDisplaySet(string nameKey, string configKey, string resourceFolderName, AssetRequestMode mode)
		{
			this.NameKey = nameKey;
			this.ConfigKey = configKey;
			if (configKey == "HorizontalBarsWithFullText")
			{
				this._drawTextStyle = 2;
			}
			else if (configKey == "HorizontalBarsWithText")
			{
				this._drawTextStyle = 1;
			}
			else
			{
				this._drawTextStyle = 0;
			}
			string str = "Images\\UI\\PlayerResourceSets\\" + resourceFolderName;
			this._hpFill = Main.Assets.Request<Texture2D>(str + "\\HP_Fill", mode);
			this._hpFillHoney = Main.Assets.Request<Texture2D>(str + "\\HP_Fill_Honey", mode);
			this._mpFill = Main.Assets.Request<Texture2D>(str + "\\MP_Fill", mode);
			this._panelLeft = Main.Assets.Request<Texture2D>(str + "\\Panel_Left", mode);
			this._panelMiddleHP = Main.Assets.Request<Texture2D>(str + "\\HP_Panel_Middle", mode);
			this._panelRightHP = Main.Assets.Request<Texture2D>(str + "\\HP_Panel_Right", mode);
			this._panelMiddleMP = Main.Assets.Request<Texture2D>(str + "\\MP_Panel_Middle", mode);
			this._panelRightMP = Main.Assets.Request<Texture2D>(str + "\\MP_Panel_Right", mode);
		}

		// Token: 0x06004184 RID: 16772 RVA: 0x0063A6A4 File Offset: 0x006388A4
		public void Draw()
		{
			this.PrepareFields(Main.LocalPlayer);
			SpriteBatch spriteBatch = Main.spriteBatch;
			int num = 16;
			int num2 = 18;
			int num3 = Main.screenWidth - 300 - 22 + num;
			if (this._drawTextStyle == 2)
			{
				num2 += 2;
				HorizontalBarsPlayerResourcesDisplaySet.DrawLifeBarText(spriteBatch, new Vector2((float)num3, (float)num2));
				HorizontalBarsPlayerResourcesDisplaySet.DrawManaText(spriteBatch);
			}
			else if (this._drawTextStyle == 1)
			{
				num2 += 4;
				HorizontalBarsPlayerResourcesDisplaySet.DrawLifeBarText(spriteBatch, new Vector2((float)num3, (float)num2));
			}
			Vector2 vector = new Vector2((float)num3, (float)num2);
			vector.X += (float)((this._maxSegmentCount - this._hpSegmentsCount) * this._panelMiddleHP.Width());
			bool flag = false;
			ResourceDrawSettings resourceDrawSettings = default(ResourceDrawSettings);
			resourceDrawSettings.ElementCount = this._hpSegmentsCount + 2;
			resourceDrawSettings.ElementIndexOffset = 0;
			resourceDrawSettings.TopLeftAnchor = vector;
			resourceDrawSettings.GetTextureMethod = new ResourceDrawSettings.TextureGetter(this.LifePanelDrawer);
			resourceDrawSettings.OffsetPerDraw = Vector2.Zero;
			resourceDrawSettings.OffsetPerDrawByTexturePercentile = Vector2.UnitX;
			resourceDrawSettings.OffsetSpriteAnchor = Vector2.Zero;
			resourceDrawSettings.OffsetSpriteAnchorByTexturePercentile = Vector2.Zero;
			resourceDrawSettings.Draw(spriteBatch, ref flag);
			resourceDrawSettings = default(ResourceDrawSettings);
			resourceDrawSettings.ElementCount = this._hpSegmentsCount;
			resourceDrawSettings.ElementIndexOffset = 0;
			resourceDrawSettings.TopLeftAnchor = vector + new Vector2(6f, 6f);
			resourceDrawSettings.GetTextureMethod = new ResourceDrawSettings.TextureGetter(this.LifeFillingDrawer);
			resourceDrawSettings.OffsetPerDraw = new Vector2((float)this._hpFill.Width(), 0f);
			resourceDrawSettings.OffsetPerDrawByTexturePercentile = Vector2.Zero;
			resourceDrawSettings.OffsetSpriteAnchor = Vector2.Zero;
			resourceDrawSettings.OffsetSpriteAnchorByTexturePercentile = Vector2.Zero;
			resourceDrawSettings.Draw(spriteBatch, ref flag);
			this._hpHovered = flag;
			flag = false;
			Vector2 vector2 = new Vector2((float)(num3 - 10), (float)(num2 + 24));
			vector2.X += (float)((this._maxSegmentCount - this._mpSegmentsCount) * this._panelMiddleMP.Width());
			resourceDrawSettings = default(ResourceDrawSettings);
			resourceDrawSettings.ElementCount = this._mpSegmentsCount + 2;
			resourceDrawSettings.ElementIndexOffset = 0;
			resourceDrawSettings.TopLeftAnchor = vector2;
			resourceDrawSettings.GetTextureMethod = new ResourceDrawSettings.TextureGetter(this.ManaPanelDrawer);
			resourceDrawSettings.OffsetPerDraw = Vector2.Zero;
			resourceDrawSettings.OffsetPerDrawByTexturePercentile = Vector2.UnitX;
			resourceDrawSettings.OffsetSpriteAnchor = Vector2.Zero;
			resourceDrawSettings.OffsetSpriteAnchorByTexturePercentile = Vector2.Zero;
			resourceDrawSettings.Draw(spriteBatch, ref flag);
			resourceDrawSettings = default(ResourceDrawSettings);
			resourceDrawSettings.ElementCount = this._mpSegmentsCount;
			resourceDrawSettings.ElementIndexOffset = 0;
			resourceDrawSettings.TopLeftAnchor = vector2 + new Vector2(6f, 6f);
			resourceDrawSettings.GetTextureMethod = new ResourceDrawSettings.TextureGetter(this.ManaFillingDrawer);
			resourceDrawSettings.OffsetPerDraw = new Vector2((float)this._mpFill.Width(), 0f);
			resourceDrawSettings.OffsetPerDrawByTexturePercentile = Vector2.Zero;
			resourceDrawSettings.OffsetSpriteAnchor = Vector2.Zero;
			resourceDrawSettings.OffsetSpriteAnchorByTexturePercentile = Vector2.Zero;
			resourceDrawSettings.Draw(spriteBatch, ref flag);
			this._mpHovered = flag;
		}

		// Token: 0x06004185 RID: 16773 RVA: 0x0063A9B0 File Offset: 0x00638BB0
		private static void DrawManaText(SpriteBatch spriteBatch)
		{
			Color color = new Color((int)Main.mouseTextColor, (int)Main.mouseTextColor, (int)Main.mouseTextColor, (int)Main.mouseTextColor);
			int num = 180;
			Player localPlayer = Main.LocalPlayer;
			string text = Lang.inter[2].Value + ":";
			string text2 = localPlayer.statMana + "/" + localPlayer.statManaMax2;
			Vector2 value = new Vector2((float)(Main.screenWidth - num), 65f);
			string text3 = text + " " + text2;
			Vector2 vector = FontAssets.MouseText.Value.MeasureString(text3);
			DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, FontAssets.MouseText.Value, text, value + new Vector2(-vector.X * 0.5f, 0f), color, 0f, default(Vector2), 1f, SpriteEffects.None, 0f, null, null);
			DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, FontAssets.MouseText.Value, text2, value + new Vector2(vector.X * 0.5f, 0f), color, 0f, new Vector2(FontAssets.MouseText.Value.MeasureString(text2).X, 0f), 1f, SpriteEffects.None, 0f, null, null);
		}

		// Token: 0x06004186 RID: 16774 RVA: 0x0063AB04 File Offset: 0x00638D04
		private static void DrawLifeBarText(SpriteBatch spriteBatch, Vector2 topLeftAnchor)
		{
			Vector2 value = topLeftAnchor + new Vector2(130f, -20f);
			Player localPlayer = Main.LocalPlayer;
			Color color = new Color((int)Main.mouseTextColor, (int)Main.mouseTextColor, (int)Main.mouseTextColor, (int)Main.mouseTextColor);
			string text = string.Concat(new object[]
			{
				Lang.inter[0].Value,
				" ",
				localPlayer.statLifeMax2,
				"/",
				localPlayer.statLifeMax2
			});
			Vector2 vector = FontAssets.MouseText.Value.MeasureString(text);
			DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, FontAssets.MouseText.Value, Lang.inter[0].Value, value + new Vector2(-vector.X * 0.5f, 0f), color, 0f, default(Vector2), 1f, SpriteEffects.None, 0f, null, null);
			DynamicSpriteFontExtensionMethods.DrawString(spriteBatch, FontAssets.MouseText.Value, localPlayer.statLife + "/" + localPlayer.statLifeMax2, value + new Vector2(vector.X * 0.5f, 0f), color, 0f, new Vector2(FontAssets.MouseText.Value.MeasureString(localPlayer.statLife + "/" + localPlayer.statLifeMax2).X, 0f), 1f, SpriteEffects.None, 0f, null, null);
		}

		// Token: 0x06004187 RID: 16775 RVA: 0x0063AC98 File Offset: 0x00638E98
		private void PrepareFields(Player player)
		{
			PlayerStatsSnapshot playerStatsSnapshot = new PlayerStatsSnapshot(player);
			this._hpSegmentsCount = (int)((float)playerStatsSnapshot.LifeMax / playerStatsSnapshot.LifePerSegment);
			this._mpSegmentsCount = (int)((float)playerStatsSnapshot.ManaMax / playerStatsSnapshot.ManaPerSegment);
			this._maxSegmentCount = 20;
			this._hpFruitCount = playerStatsSnapshot.LifeFruitCount;
			this._hpPercent = (float)playerStatsSnapshot.Life / (float)playerStatsSnapshot.LifeMax;
			this._mpPercent = (float)playerStatsSnapshot.Mana / (float)playerStatsSnapshot.ManaMax;
		}

		// Token: 0x06004188 RID: 16776 RVA: 0x0063AD18 File Offset: 0x00638F18
		private void LifePanelDrawer(int elementIndex, int firstElementIndex, int lastElementIndex, out Asset<Texture2D> sprite, out Vector2 offset, out float drawScale, out Rectangle? sourceRect)
		{
			sourceRect = null;
			offset = Vector2.Zero;
			sprite = this._panelLeft;
			drawScale = 1f;
			if (elementIndex == lastElementIndex)
			{
				sprite = this._panelRightHP;
				offset = new Vector2(-16f, -10f);
				return;
			}
			if (elementIndex != firstElementIndex)
			{
				sprite = this._panelMiddleHP;
			}
		}

		// Token: 0x06004189 RID: 16777 RVA: 0x0063AD7C File Offset: 0x00638F7C
		private void ManaPanelDrawer(int elementIndex, int firstElementIndex, int lastElementIndex, out Asset<Texture2D> sprite, out Vector2 offset, out float drawScale, out Rectangle? sourceRect)
		{
			sourceRect = null;
			offset = Vector2.Zero;
			sprite = this._panelLeft;
			drawScale = 1f;
			if (elementIndex == lastElementIndex)
			{
				sprite = this._panelRightMP;
				offset = new Vector2(-16f, -6f);
				return;
			}
			if (elementIndex != firstElementIndex)
			{
				sprite = this._panelMiddleMP;
			}
		}

		// Token: 0x0600418A RID: 16778 RVA: 0x0063ADDF File Offset: 0x00638FDF
		private void LifeFillingDrawer(int elementIndex, int firstElementIndex, int lastElementIndex, out Asset<Texture2D> sprite, out Vector2 offset, out float drawScale, out Rectangle? sourceRect)
		{
			sprite = this._hpFill;
			if (elementIndex >= this._hpSegmentsCount - this._hpFruitCount)
			{
				sprite = this._hpFillHoney;
			}
			HorizontalBarsPlayerResourcesDisplaySet.FillBarByValues(elementIndex, sprite, this._hpSegmentsCount, this._hpPercent, out offset, out drawScale, out sourceRect);
		}

		// Token: 0x0600418B RID: 16779 RVA: 0x0063AE20 File Offset: 0x00639020
		private static void FillBarByValues(int elementIndex, Asset<Texture2D> sprite, int segmentsCount, float fillPercent, out Vector2 offset, out float drawScale, out Rectangle? sourceRect)
		{
			sourceRect = null;
			offset = Vector2.Zero;
			float num = 1f / (float)segmentsCount;
			float t = 1f - fillPercent;
			float lerpValue = Utils.GetLerpValue(num * (float)elementIndex, num * (float)(elementIndex + 1), t, true);
			float num2 = 1f - lerpValue;
			drawScale = 1f;
			Rectangle rectangle = sprite.Frame(1, 1, 0, 0, 0, 0);
			int num3 = (int)((float)rectangle.Width * (1f - num2));
			offset.X += (float)num3;
			rectangle.X += num3;
			rectangle.Width -= num3;
			sourceRect = new Rectangle?(rectangle);
		}

		// Token: 0x0600418C RID: 16780 RVA: 0x0063AED5 File Offset: 0x006390D5
		private void ManaFillingDrawer(int elementIndex, int firstElementIndex, int lastElementIndex, out Asset<Texture2D> sprite, out Vector2 offset, out float drawScale, out Rectangle? sourceRect)
		{
			sprite = this._mpFill;
			HorizontalBarsPlayerResourcesDisplaySet.FillBarByValues(elementIndex, sprite, this._mpSegmentsCount, this._mpPercent, out offset, out drawScale, out sourceRect);
		}

		// Token: 0x0600418D RID: 16781 RVA: 0x0063AEFB File Offset: 0x006390FB
		public void TryToHover()
		{
			if (this._hpHovered)
			{
				CommonResourceBarMethods.DrawLifeMouseOver();
			}
			if (this._mpHovered)
			{
				CommonResourceBarMethods.DrawManaMouseOver();
			}
		}

		// Token: 0x04006CF1 RID: 27889
		private int _maxSegmentCount;

		// Token: 0x04006CF2 RID: 27890
		private int _hpSegmentsCount;

		// Token: 0x04006CF3 RID: 27891
		private int _mpSegmentsCount;

		// Token: 0x04006CF4 RID: 27892
		private int _hpFruitCount;

		// Token: 0x04006CF5 RID: 27893
		private float _hpPercent;

		// Token: 0x04006CF6 RID: 27894
		private float _mpPercent;

		// Token: 0x04006CF7 RID: 27895
		private byte _drawTextStyle;

		// Token: 0x04006CF8 RID: 27896
		private bool _hpHovered;

		// Token: 0x04006CF9 RID: 27897
		private bool _mpHovered;

		// Token: 0x04006CFA RID: 27898
		private Asset<Texture2D> _hpFill;

		// Token: 0x04006CFB RID: 27899
		private Asset<Texture2D> _hpFillHoney;

		// Token: 0x04006CFC RID: 27900
		private Asset<Texture2D> _mpFill;

		// Token: 0x04006CFD RID: 27901
		private Asset<Texture2D> _panelLeft;

		// Token: 0x04006CFE RID: 27902
		private Asset<Texture2D> _panelMiddleHP;

		// Token: 0x04006CFF RID: 27903
		private Asset<Texture2D> _panelRightHP;

		// Token: 0x04006D00 RID: 27904
		private Asset<Texture2D> _panelMiddleMP;

		// Token: 0x04006D01 RID: 27905
		private Asset<Texture2D> _panelRightMP;
	}
}
