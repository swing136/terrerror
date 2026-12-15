using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent.Animations;
using Terraria.GameContent.Skies.CreditsRoll;
using Terraria.Graphics.Effects;

namespace Terraria.GameContent.Skies
{
	// Token: 0x02000A33 RID: 2611
	public class CreditsRollSky : CustomSky
	{
		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06004D7B RID: 19835 RVA: 0x006C4534 File Offset: 0x006C2734
		public int AmountOfTimeNeededForFullPlay
		{
			get
			{
				return this._endTime;
			}
		}

		// Token: 0x06004D7C RID: 19836 RVA: 0x006C453C File Offset: 0x006C273C
		public CreditsRollSky()
		{
			this.EnsureSegmentsAreMade();
		}

		// Token: 0x06004D7D RID: 19837 RVA: 0x006C456C File Offset: 0x006C276C
		public override void Update(GameTime gameTime)
		{
			if (FocusHelper.PauseSkies)
			{
				return;
			}
			this._currentTime++;
			float num = 0.008333334f;
			if (Main.gameMenu)
			{
				num = 0.06666667f;
			}
			this._opacity = MathHelper.Clamp(this._opacity + num * (float)this._wantsToBeSeen.ToDirectionInt(), 0f, 1f);
			if (this._opacity == 0f && !this._wantsToBeSeen)
			{
				this._isActive = false;
				return;
			}
			bool flag = true;
			if (!Main.CanPlayCreditsRoll())
			{
				flag = false;
			}
			if (this._currentTime >= this._endTime)
			{
				flag = false;
			}
			if (!flag)
			{
				SkyManager.Instance.Deactivate("CreditsRoll", new object[0]);
			}
		}

		// Token: 0x06004D7E RID: 19838 RVA: 0x006C4624 File Offset: 0x006C2824
		public override void Draw(SpriteBatch spriteBatch, float minDepth, float maxDepth)
		{
			float num = 1f;
			if (num < minDepth || num > maxDepth)
			{
				return;
			}
			Vector2 anchorPositionOnScreen = Main.ScreenSize.ToVector2() / 2f;
			if (Main.gameMenu)
			{
				anchorPositionOnScreen.Y = 300f * Main.UIScaleMatrix.M22 / Main.BackgroundViewMatrix.Zoom.Y;
			}
			GameAnimationSegment gameAnimationSegment = new GameAnimationSegment
			{
				SpriteBatch = spriteBatch,
				AnchorPositionOnScreen = anchorPositionOnScreen,
				TimeInAnimation = this._currentTime,
				DisplayOpacity = this._opacity
			};
			List<IAnimationSegment> list = this._segmentsInGame;
			if (Main.gameMenu)
			{
				list = this._segmentsInMainMenu;
			}
			for (int i = 0; i < list.Count; i++)
			{
				list[i].Draw(ref gameAnimationSegment);
			}
		}

		// Token: 0x06004D7F RID: 19839 RVA: 0x006C46F1 File Offset: 0x006C28F1
		public override bool IsActive()
		{
			return this._isActive;
		}

		// Token: 0x06004D80 RID: 19840 RVA: 0x006C46F9 File Offset: 0x006C28F9
		public override void Reset()
		{
			this._currentTime = 0;
			this.EnsureSegmentsAreMade();
			this._isActive = false;
			this._wantsToBeSeen = false;
		}

		// Token: 0x06004D81 RID: 19841 RVA: 0x006C4716 File Offset: 0x006C2916
		public override void Activate(Vector2 position, params object[] args)
		{
			this._isActive = true;
			this._wantsToBeSeen = true;
			if (this._opacity == 0f)
			{
				this.EnsureSegmentsAreMade();
				this._currentTime = 0;
			}
		}

		// Token: 0x06004D82 RID: 19842 RVA: 0x006C4740 File Offset: 0x006C2940
		private void EnsureSegmentsAreMade()
		{
			if (this._segmentsInMainMenu.Count > 0 && this._segmentsInGame.Count > 0)
			{
				return;
			}
			this._segmentsInGame.Clear();
			this._composer.FillSegments(this._segmentsInGame, out this._endTime, true);
			this._segmentsInMainMenu.Clear();
			this._composer.FillSegments(this._segmentsInMainMenu, out this._endTime, false);
		}

		// Token: 0x06004D83 RID: 19843 RVA: 0x006C47B0 File Offset: 0x006C29B0
		public override void Deactivate(params object[] args)
		{
			this._wantsToBeSeen = false;
		}

		// Token: 0x040074EB RID: 29931
		private int _endTime;

		// Token: 0x040074EC RID: 29932
		private int _currentTime;

		// Token: 0x040074ED RID: 29933
		private CreditsRollComposer _composer = new CreditsRollComposer();

		// Token: 0x040074EE RID: 29934
		private List<IAnimationSegment> _segmentsInGame = new List<IAnimationSegment>();

		// Token: 0x040074EF RID: 29935
		private List<IAnimationSegment> _segmentsInMainMenu = new List<IAnimationSegment>();

		// Token: 0x040074F0 RID: 29936
		private bool _isActive;

		// Token: 0x040074F1 RID: 29937
		private bool _wantsToBeSeen;

		// Token: 0x040074F2 RID: 29938
		private float _opacity;
	}
}
