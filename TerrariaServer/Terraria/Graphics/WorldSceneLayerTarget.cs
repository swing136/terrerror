using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics
{
	// Token: 0x0200044F RID: 1103
	public class WorldSceneLayerTarget
	{
		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06002A33 RID: 10803 RVA: 0x0058A39C File Offset: 0x0058859C
		public Texture2D Texture
		{
			get
			{
				return this._target;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06002A34 RID: 10804 RVA: 0x0058A3A4 File Offset: 0x005885A4
		public Vector2 Position
		{
			get
			{
				return this._position;
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06002A35 RID: 10805 RVA: 0x0058A3AC File Offset: 0x005885AC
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

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06002A36 RID: 10806 RVA: 0x0058A455 File Offset: 0x00588655
		public bool IsContentLost
		{
			get
			{
				return this._target.IsContentLost;
			}
		}

		// Token: 0x06002A37 RID: 10807 RVA: 0x0058A462 File Offset: 0x00588662
		public WorldSceneLayerTarget(GraphicsDevice graphicsDevice, int width, int height)
		{
			this._target = new RenderTarget2D(graphicsDevice, width, height, false, graphicsDevice.PresentationParameters.BackBufferFormat, DepthFormat.None);
		}

		// Token: 0x06002A38 RID: 10808 RVA: 0x0058A488 File Offset: 0x00588688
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

		// Token: 0x06002A39 RID: 10809 RVA: 0x0058A592 File Offset: 0x00588792
		public void Dispose()
		{
			this._target.Dispose();
		}

		// Token: 0x04005B4E RID: 23374
		private readonly RenderTarget2D _target;

		// Token: 0x04005B4F RID: 23375
		private Vector2 _position;
	}
}
