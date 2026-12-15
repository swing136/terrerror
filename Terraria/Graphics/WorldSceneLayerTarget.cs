using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics
{
	// Token: 0x02000451 RID: 1105
	public class WorldSceneLayerTarget
	{
		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06002B65 RID: 11109 RVA: 0x00595112 File Offset: 0x00593312
		public Texture2D Texture
		{
			get
			{
				return this._target;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06002B66 RID: 11110 RVA: 0x0059511A File Offset: 0x0059331A
		public Vector2 Position
		{
			get
			{
				return this._position;
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06002B67 RID: 11111 RVA: 0x00595124 File Offset: 0x00593324
		public bool IsPartiallyOffscreen
		{
			get
			{
				if (this._position == Vector2.Zero)
				{
					return true;
				}
				Vector2 value = new Vector2((float)this._target.Width, (float)this._target.Height);
				Vector2 vector = this.Position + value / 2f - Main.Camera.Center;
				Vector2 vector2 = (value - Main.Camera.ScaledSize) / 2f;
				return Math.Abs(vector.X) > vector2.X || Math.Abs(vector.Y) > vector2.Y;
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06002B68 RID: 11112 RVA: 0x005951CD File Offset: 0x005933CD
		public bool IsContentLost
		{
			get
			{
				return this._target.IsContentLost;
			}
		}

		// Token: 0x06002B69 RID: 11113 RVA: 0x005951DA File Offset: 0x005933DA
		public WorldSceneLayerTarget(GraphicsDevice graphicsDevice, int width, int height)
		{
			this._target = new RenderTarget2D(graphicsDevice, width, height, false, graphicsDevice.PresentationParameters.BackBufferFormat, DepthFormat.None);
		}

		// Token: 0x06002B6A RID: 11114 RVA: 0x00595200 File Offset: 0x00593400
		public void UpdateContent(Action render)
		{
			Vector2 screenPosition = Main.screenPosition;
			Point screenSize = Main.ScreenSize;
			Vector2 zoom = Main.GameViewMatrix.Zoom;
			Vector2 center = Main.Camera.Center;
			Main.screenWidth = this._target.Width - Main.offScreenRange * 2;
			Main.screenHeight = this._target.Height - Main.offScreenRange * 2;
			Main.screenPosition = Utils.Round(center - Main.ScreenSize.ToVector2() / 2f);
			Main.GameViewMatrix.Zoom = Vector2.One;
			GraphicsDevice graphicsDevice = Main.instance.GraphicsDevice;
			RenderTargetBinding[] renderTargets = graphicsDevice.GetRenderTargets();
			graphicsDevice.SetRenderTarget(this._target);
			graphicsDevice.Clear(Color.Transparent);
			this._position = Main.screenPosition - new Vector2((float)Main.offScreenRange, (float)Main.offScreenRange);
			render();
			graphicsDevice.SetRenderTargets(renderTargets);
			Main.screenPosition = screenPosition;
			Main.screenWidth = screenSize.X;
			Main.screenHeight = screenSize.Y;
			Main.GameViewMatrix.Zoom = zoom;
		}

		// Token: 0x06002B6B RID: 11115 RVA: 0x0059530A File Offset: 0x0059350A
		public void Dispose()
		{
			this._target.Dispose();
		}

		// Token: 0x04005C1E RID: 23582
		private readonly RenderTarget2D _target;

		// Token: 0x04005C1F RID: 23583
		private Vector2 _position;
	}
}
