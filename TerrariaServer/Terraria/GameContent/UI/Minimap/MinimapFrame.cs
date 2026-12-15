using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.Testing;

namespace Terraria.GameContent.UI.Minimap
{
	// Token: 0x02000654 RID: 1620
	public class MinimapFrame : IConfigKeyHolder
	{
		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x0600396C RID: 14700 RVA: 0x0060CCC6 File Offset: 0x0060AEC6
		// (set) Token: 0x0600396D RID: 14701 RVA: 0x0060CCCE File Offset: 0x0060AECE
		public string ConfigKey { get; set; }

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x0600396E RID: 14702 RVA: 0x0060CCD7 File Offset: 0x0060AED7
		// (set) Token: 0x0600396F RID: 14703 RVA: 0x0060CCDF File Offset: 0x0060AEDF
		public string NameKey { get; set; }

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06003970 RID: 14704 RVA: 0x0060CCE8 File Offset: 0x0060AEE8
		// (set) Token: 0x06003971 RID: 14705 RVA: 0x0060CCF0 File Offset: 0x0060AEF0
		public Vector2 MinimapPosition { get; set; }

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06003972 RID: 14706 RVA: 0x0060CCF9 File Offset: 0x0060AEF9
		// (set) Token: 0x06003973 RID: 14707 RVA: 0x0060CD0C File Offset: 0x0060AF0C
		private Vector2 FramePosition
		{
			get
			{
				return this.MinimapPosition + this._frameOffset;
			}
			set
			{
				this.MinimapPosition = value - this._frameOffset;
			}
		}

		// Token: 0x06003974 RID: 14708 RVA: 0x0060CD20 File Offset: 0x0060AF20
		public MinimapFrame(Asset<Texture2D> frameTexture, Vector2 frameOffset)
		{
			this._frameTexture = frameTexture;
			this._frameOffset = frameOffset;
		}

		// Token: 0x06003975 RID: 14709 RVA: 0x0060CD36 File Offset: 0x0060AF36
		public void SetResetButton(Asset<Texture2D> hoverTexture, Vector2 position)
		{
			this._resetButton = new MinimapFrame.Button(hoverTexture, position, delegate()
			{
				this.ResetZoom();
			});
		}

		// Token: 0x06003976 RID: 14710 RVA: 0x0060CD51 File Offset: 0x0060AF51
		private void ResetZoom()
		{
			Main.mapMinimapScale = 1.05f;
		}

		// Token: 0x06003977 RID: 14711 RVA: 0x0060CD5D File Offset: 0x0060AF5D
		public void SetZoomInButton(Asset<Texture2D> hoverTexture, Vector2 position)
		{
			this._zoomInButton = new MinimapFrame.Button(hoverTexture, position, delegate()
			{
				this.ZoomInButton();
			});
		}

		// Token: 0x06003978 RID: 14712 RVA: 0x0060CD78 File Offset: 0x0060AF78
		private void ZoomInButton()
		{
			Main.mapMinimapScale *= 1.025f;
		}

		// Token: 0x06003979 RID: 14713 RVA: 0x0060CD8A File Offset: 0x0060AF8A
		public void SetZoomOutButton(Asset<Texture2D> hoverTexture, Vector2 position)
		{
			this._zoomOutButton = new MinimapFrame.Button(hoverTexture, position, delegate()
			{
				this.ZoomOutButton();
			});
		}

		// Token: 0x0600397A RID: 14714 RVA: 0x0060CDA5 File Offset: 0x0060AFA5
		private void ZoomOutButton()
		{
			Main.mapMinimapScale *= 0.975f;
		}

		// Token: 0x0600397B RID: 14715 RVA: 0x0060CDB8 File Offset: 0x0060AFB8
		public void Update()
		{
			this.ValidateState();
			MinimapFrame.Button button = null;
			if (this._zoomInButton.IsHighlighted)
			{
				button = this._zoomInButton;
			}
			if (this._zoomOutButton.IsHighlighted)
			{
				button = this._zoomOutButton;
			}
			if (this._resetButton.IsHighlighted)
			{
				button = this._resetButton;
			}
			this._zoomInButton.IsHighlighted = false;
			this._zoomOutButton.IsHighlighted = false;
			this._resetButton.IsHighlighted = false;
			MinimapFrame.Button buttonUnderMouse = this.GetButtonUnderMouse();
			if (buttonUnderMouse != null && !PlayerInput.IgnoreMouseInterface && !Main.LocalPlayer.controlTorch)
			{
				Main.instance.MouseTextNoOverride(string.Empty, 0, 0, -1, -1, -1, -1, 0);
				buttonUnderMouse.IsHighlighted = true;
				Main.LocalPlayer.mouseInterface = true;
				if (button != buttonUnderMouse)
				{
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				}
				if (Main.mouseLeft)
				{
					buttonUnderMouse.Click();
					if (Main.mouseLeftRelease)
					{
						SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
					}
				}
			}
		}

		// Token: 0x0600397C RID: 14716 RVA: 0x0060CEB4 File Offset: 0x0060B0B4
		public void DrawBackground(SpriteBatch spriteBatch)
		{
			this.ValidateState();
			spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)this.MinimapPosition.X - 6, (int)this.MinimapPosition.Y - 6, 244, 244), Color.Black * Main.mapMinimapAlpha);
		}

		// Token: 0x0600397D RID: 14717 RVA: 0x0060CF14 File Offset: 0x0060B114
		public void DrawForeground(SpriteBatch spriteBatch)
		{
			this.ValidateState();
			spriteBatch.Draw(this._frameTexture.Value, this.FramePosition, Color.White);
			this._zoomInButton.Draw(spriteBatch, this.FramePosition);
			this._zoomOutButton.Draw(spriteBatch, this.FramePosition);
			this._resetButton.Draw(spriteBatch, this.FramePosition);
		}

		// Token: 0x0600397E RID: 14718 RVA: 0x0060CF7C File Offset: 0x0060B17C
		private MinimapFrame.Button GetButtonUnderMouse()
		{
			Vector2 testPoint = new Vector2((float)Main.mouseX, (float)Main.mouseY);
			if (this._zoomInButton.IsTouchingPoint(testPoint, this.FramePosition))
			{
				return this._zoomInButton;
			}
			if (this._zoomOutButton.IsTouchingPoint(testPoint, this.FramePosition))
			{
				return this._zoomOutButton;
			}
			if (this._resetButton.IsTouchingPoint(testPoint, this.FramePosition))
			{
				return this._resetButton;
			}
			return null;
		}

		// Token: 0x0600397F RID: 14719 RVA: 0x0060CFEE File Offset: 0x0060B1EE
		private void ValidateState()
		{
			Invariant.Assert(this._zoomInButton != null, "Zoom In button texture must be set.");
			Invariant.Assert(this._zoomOutButton != null, "Zoom Out button texture must be set.");
			Invariant.Assert(this._resetButton != null, "Reset button texture must be set.");
		}

		// Token: 0x0400688B RID: 26763
		private const float DEFAULT_ZOOM = 1.05f;

		// Token: 0x0400688C RID: 26764
		private const float ZOOM_OUT_MULTIPLIER = 0.975f;

		// Token: 0x0400688D RID: 26765
		private const float ZOOM_IN_MULTIPLIER = 1.025f;

		// Token: 0x04006891 RID: 26769
		private readonly Asset<Texture2D> _frameTexture;

		// Token: 0x04006892 RID: 26770
		private readonly Vector2 _frameOffset;

		// Token: 0x04006893 RID: 26771
		private MinimapFrame.Button _resetButton;

		// Token: 0x04006894 RID: 26772
		private MinimapFrame.Button _zoomInButton;

		// Token: 0x04006895 RID: 26773
		private MinimapFrame.Button _zoomOutButton;

		// Token: 0x02000655 RID: 1621
		private class Button
		{
			// Token: 0x1700048C RID: 1164
			// (get) Token: 0x06003983 RID: 14723 RVA: 0x0060D041 File Offset: 0x0060B241
			private Vector2 Size
			{
				get
				{
					return new Vector2((float)this._hoverTexture.Width(), (float)this._hoverTexture.Height());
				}
			}

			// Token: 0x06003984 RID: 14724 RVA: 0x0060D060 File Offset: 0x0060B260
			public Button(Asset<Texture2D> hoverTexture, Vector2 position, Action mouseDownCallback)
			{
				this._position = position;
				this._hoverTexture = hoverTexture;
				this._onMouseDown = mouseDownCallback;
			}

			// Token: 0x06003985 RID: 14725 RVA: 0x0060D07D File Offset: 0x0060B27D
			public void Click()
			{
				this._onMouseDown();
			}

			// Token: 0x06003986 RID: 14726 RVA: 0x0060D08A File Offset: 0x0060B28A
			public void Draw(SpriteBatch spriteBatch, Vector2 parentPosition)
			{
				if (!this.IsHighlighted)
				{
					return;
				}
				spriteBatch.Draw(this._hoverTexture.Value, this._position + parentPosition, Color.White);
			}

			// Token: 0x06003987 RID: 14727 RVA: 0x0060D0B8 File Offset: 0x0060B2B8
			public bool IsTouchingPoint(Vector2 testPoint, Vector2 parentPosition)
			{
				Vector2 value = this._position + parentPosition + this.Size * 0.5f;
				Vector2 vector = Vector2.Max(this.Size, new Vector2(22f, 22f)) * 0.5f;
				Vector2 vector2 = testPoint - value;
				return Math.Abs(vector2.X) < vector.X && Math.Abs(vector2.Y) < vector.Y;
			}

			// Token: 0x04006896 RID: 26774
			public bool IsHighlighted;

			// Token: 0x04006897 RID: 26775
			private readonly Vector2 _position;

			// Token: 0x04006898 RID: 26776
			private readonly Asset<Texture2D> _hoverTexture;

			// Token: 0x04006899 RID: 26777
			private readonly Action _onMouseDown;
		}
	}
}
