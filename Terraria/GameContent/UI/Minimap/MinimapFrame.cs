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
	// Token: 0x02000836 RID: 2102
	public class MinimapFrame : IConfigKeyHolder
	{
		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x060041B7 RID: 16823 RVA: 0x0063B934 File Offset: 0x00639B34
		// (set) Token: 0x060041B8 RID: 16824 RVA: 0x0063B93C File Offset: 0x00639B3C
		public string ConfigKey { get; set; }

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x060041B9 RID: 16825 RVA: 0x0063B945 File Offset: 0x00639B45
		// (set) Token: 0x060041BA RID: 16826 RVA: 0x0063B94D File Offset: 0x00639B4D
		public string NameKey { get; set; }

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x060041BB RID: 16827 RVA: 0x0063B956 File Offset: 0x00639B56
		// (set) Token: 0x060041BC RID: 16828 RVA: 0x0063B95E File Offset: 0x00639B5E
		public Vector2 MinimapPosition { get; set; }

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x060041BD RID: 16829 RVA: 0x0063B967 File Offset: 0x00639B67
		// (set) Token: 0x060041BE RID: 16830 RVA: 0x0063B97A File Offset: 0x00639B7A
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

		// Token: 0x060041BF RID: 16831 RVA: 0x0063B98E File Offset: 0x00639B8E
		public MinimapFrame(Asset<Texture2D> frameTexture, Vector2 frameOffset)
		{
			this._frameTexture = frameTexture;
			this._frameOffset = frameOffset;
		}

		// Token: 0x060041C0 RID: 16832 RVA: 0x0063B9A4 File Offset: 0x00639BA4
		public void SetResetButton(Asset<Texture2D> hoverTexture, Vector2 position)
		{
			this._resetButton = new MinimapFrame.Button(hoverTexture, position, delegate()
			{
				this.ResetZoom();
			});
		}

		// Token: 0x060041C1 RID: 16833 RVA: 0x0063B9BF File Offset: 0x00639BBF
		private void ResetZoom()
		{
			Main.mapMinimapScale = 1.05f;
		}

		// Token: 0x060041C2 RID: 16834 RVA: 0x0063B9CB File Offset: 0x00639BCB
		public void SetZoomInButton(Asset<Texture2D> hoverTexture, Vector2 position)
		{
			this._zoomInButton = new MinimapFrame.Button(hoverTexture, position, delegate()
			{
				this.ZoomInButton();
			});
		}

		// Token: 0x060041C3 RID: 16835 RVA: 0x0063B9E6 File Offset: 0x00639BE6
		private void ZoomInButton()
		{
			Main.mapMinimapScale *= 1.025f;
		}

		// Token: 0x060041C4 RID: 16836 RVA: 0x0063B9F8 File Offset: 0x00639BF8
		public void SetZoomOutButton(Asset<Texture2D> hoverTexture, Vector2 position)
		{
			this._zoomOutButton = new MinimapFrame.Button(hoverTexture, position, delegate()
			{
				this.ZoomOutButton();
			});
		}

		// Token: 0x060041C5 RID: 16837 RVA: 0x0063BA13 File Offset: 0x00639C13
		private void ZoomOutButton()
		{
			Main.mapMinimapScale *= 0.975f;
		}

		// Token: 0x060041C6 RID: 16838 RVA: 0x0063BA28 File Offset: 0x00639C28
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

		// Token: 0x060041C7 RID: 16839 RVA: 0x0063BB24 File Offset: 0x00639D24
		public void DrawBackground(SpriteBatch spriteBatch)
		{
			this.ValidateState();
			spriteBatch.Draw(TextureAssets.MagicPixel.Value, new Rectangle((int)this.MinimapPosition.X - 6, (int)this.MinimapPosition.Y - 6, 244, 244), Color.Black * Main.mapMinimapAlpha);
		}

		// Token: 0x060041C8 RID: 16840 RVA: 0x0063BB84 File Offset: 0x00639D84
		public void DrawForeground(SpriteBatch spriteBatch)
		{
			this.ValidateState();
			spriteBatch.Draw(this._frameTexture.Value, this.FramePosition, Color.White);
			this._zoomInButton.Draw(spriteBatch, this.FramePosition);
			this._zoomOutButton.Draw(spriteBatch, this.FramePosition);
			this._resetButton.Draw(spriteBatch, this.FramePosition);
		}

		// Token: 0x060041C9 RID: 16841 RVA: 0x0063BBEC File Offset: 0x00639DEC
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

		// Token: 0x060041CA RID: 16842 RVA: 0x0063BC5E File Offset: 0x00639E5E
		private void ValidateState()
		{
			Invariant.Assert(this._zoomInButton != null, "Zoom In button texture must be set.");
			Invariant.Assert(this._zoomOutButton != null, "Zoom Out button texture must be set.");
			Invariant.Assert(this._resetButton != null, "Reset button texture must be set.");
		}

		// Token: 0x04006D20 RID: 27936
		private const float DEFAULT_ZOOM = 1.05f;

		// Token: 0x04006D21 RID: 27937
		private const float ZOOM_OUT_MULTIPLIER = 0.975f;

		// Token: 0x04006D22 RID: 27938
		private const float ZOOM_IN_MULTIPLIER = 1.025f;

		// Token: 0x04006D26 RID: 27942
		private readonly Asset<Texture2D> _frameTexture;

		// Token: 0x04006D27 RID: 27943
		private readonly Vector2 _frameOffset;

		// Token: 0x04006D28 RID: 27944
		private MinimapFrame.Button _resetButton;

		// Token: 0x04006D29 RID: 27945
		private MinimapFrame.Button _zoomInButton;

		// Token: 0x04006D2A RID: 27946
		private MinimapFrame.Button _zoomOutButton;

		// Token: 0x02000837 RID: 2103
		private class Button
		{
			// Token: 0x170004E5 RID: 1253
			// (get) Token: 0x060041CE RID: 16846 RVA: 0x0063BCB1 File Offset: 0x00639EB1
			private Vector2 Size
			{
				get
				{
					return new Vector2((float)this._hoverTexture.Width(), (float)this._hoverTexture.Height());
				}
			}

			// Token: 0x060041CF RID: 16847 RVA: 0x0063BCD0 File Offset: 0x00639ED0
			public Button(Asset<Texture2D> hoverTexture, Vector2 position, Action mouseDownCallback)
			{
				this._position = position;
				this._hoverTexture = hoverTexture;
				this._onMouseDown = mouseDownCallback;
			}

			// Token: 0x060041D0 RID: 16848 RVA: 0x0063BCED File Offset: 0x00639EED
			public void Click()
			{
				this._onMouseDown();
			}

			// Token: 0x060041D1 RID: 16849 RVA: 0x0063BCFA File Offset: 0x00639EFA
			public void Draw(SpriteBatch spriteBatch, Vector2 parentPosition)
			{
				if (!this.IsHighlighted)
				{
					return;
				}
				spriteBatch.Draw(this._hoverTexture.Value, this._position + parentPosition, Color.White);
			}

			// Token: 0x060041D2 RID: 16850 RVA: 0x0063BD28 File Offset: 0x00639F28
			public bool IsTouchingPoint(Vector2 testPoint, Vector2 parentPosition)
			{
				Vector2 value = this._position + parentPosition + this.Size * 0.5f;
				Vector2 vector = Vector2.Max(this.Size, new Vector2(22f, 22f)) * 0.5f;
				Vector2 vector2 = testPoint - value;
				return Math.Abs(vector2.X) < vector.X && Math.Abs(vector2.Y) < vector.Y;
			}

			// Token: 0x04006D2B RID: 27947
			public bool IsHighlighted;

			// Token: 0x04006D2C RID: 27948
			private readonly Vector2 _position;

			// Token: 0x04006D2D RID: 27949
			private readonly Asset<Texture2D> _hoverTexture;

			// Token: 0x04006D2E RID: 27950
			private readonly Action _onMouseDown;
		}
	}
}
