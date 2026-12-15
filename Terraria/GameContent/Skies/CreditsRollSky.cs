using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameContent.Animations;
using Terraria.GameContent.Skies.CreditsRoll;
using Terraria.Graphics.Effects;

namespace Terraria.GameContent.Skies
{
	// Token: 0x020008FE RID: 2302
	public class CreditsRollSky : CustomSky
	{
		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x0600476B RID: 18283 RVA: 0x006838ED File Offset: 0x00681AED
		public int AmountOfTimeNeededForFullPlay
		{
			get
			{
				return this._endTime;
			}
		}

		// Token: 0x0600476C RID: 18284 RVA: 0x006838F5 File Offset: 0x00681AF5
		public CreditsRollSky()
		{
			this.EnsureSegmentsAreMade();
		}

		// Token: 0x0600476D RID: 18285 RVA: 0x00683924 File Offset: 0x00681B24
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

		// Token: 0x0600476E RID: 18286 RVA: 0x006839DC File Offset: 0x00681BDC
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

		// Token: 0x0600476F RID: 18287 RVA: 0x00683AA9 File Offset: 0x00681CA9
		public override bool IsActive()
		{
			return this._isActive;
		}

		// Token: 0x06004770 RID: 18288 RVA: 0x00683AB1 File Offset: 0x00681CB1
		public override void Reset()
		{
			this._currentTime = 0;
			this.EnsureSegmentsAreMade();
			this._isActive = false;
			this._wantsToBeSeen = false;
		}

		// Token: 0x06004771 RID: 18289 RVA: 0x00683ACE File Offset: 0x00681CCE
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

		// Token: 0x06004772 RID: 18290 RVA: 0x00683AF8 File Offset: 0x00681CF8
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

		// Token: 0x06004773 RID: 18291 RVA: 0x00683B68 File Offset: 0x00681D68
		public override void Deactivate(params object[] args)
		{
			this._wantsToBeSeen = false;
		}

		// Token: 0x04007115 RID: 28949
		private int _endTime;

		// Token: 0x04007116 RID: 28950
		private int _currentTime;

		// Token: 0x04007117 RID: 28951
		private CreditsRollComposer _composer = new CreditsRollComposer();

		// Token: 0x04007118 RID: 28952
		private List<IAnimationSegment> _segmentsInGame = new List<IAnimationSegment>();

		// Token: 0x04007119 RID: 28953
		private List<IAnimationSegment> _segmentsInMainMenu = new List<IAnimationSegment>();

		// Token: 0x0400711A RID: 28954
		private bool _isActive;

		// Token: 0x0400711B RID: 28955
		private bool _wantsToBeSeen;

		// Token: 0x0400711C RID: 28956
		private float _opacity;
	}
}
