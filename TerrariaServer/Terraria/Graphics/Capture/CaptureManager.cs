using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Testing;

namespace Terraria.Graphics.Capture
{
	// Token: 0x02000473 RID: 1139
	public class CaptureManager : IDisposable
	{
		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06002B43 RID: 11075 RVA: 0x0059216C File Offset: 0x0059036C
		public bool IsCapturing
		{
			get
			{
				if (Main.dedServ)
				{
					return false;
				}
				Invariant.Assert(this._camera != null, "Camera should never be null!");
				return this._camera.IsCapturing;
			}
		}

		// Token: 0x06002B44 RID: 11076 RVA: 0x00592195 File Offset: 0x00590395
		public CaptureManager()
		{
			this._interface = new CaptureInterface();
			if (!Main.dedServ)
			{
				this._camera = new CaptureCamera(Main.instance.GraphicsDevice);
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06002B45 RID: 11077 RVA: 0x005921C4 File Offset: 0x005903C4
		// (set) Token: 0x06002B46 RID: 11078 RVA: 0x005921D1 File Offset: 0x005903D1
		public bool Active
		{
			get
			{
				return this._interface.Active;
			}
			set
			{
				if (Main.CaptureModeDisabled)
				{
					return;
				}
				if (this._interface.Active != value)
				{
					this._interface.ToggleCamera(value);
				}
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06002B47 RID: 11079 RVA: 0x005921F5 File Offset: 0x005903F5
		public bool UsingMap
		{
			get
			{
				return this.Active && this._interface.UsingMap();
			}
		}

		// Token: 0x06002B48 RID: 11080 RVA: 0x0059220C File Offset: 0x0059040C
		public void Scrolling()
		{
			this._interface.Scrolling();
		}

		// Token: 0x06002B49 RID: 11081 RVA: 0x00592219 File Offset: 0x00590419
		public void Update(CaptureInterface.SelectionContext context)
		{
			this._interface.Update(context);
		}

		// Token: 0x06002B4A RID: 11082 RVA: 0x00592227 File Offset: 0x00590427
		public void Draw(SpriteBatch sb)
		{
			this._interface.Draw(sb);
		}

		// Token: 0x06002B4B RID: 11083 RVA: 0x00592235 File Offset: 0x00590435
		public float GetProgress()
		{
			return this._camera.GetProgress();
		}

		// Token: 0x06002B4C RID: 11084 RVA: 0x00592244 File Offset: 0x00590444
		public void Capture()
		{
			CaptureSettings settings = new CaptureSettings
			{
				Area = new Rectangle(2660, 100, 1000, 1000),
				UseScaling = false
			};
			this.Capture(settings);
		}

		// Token: 0x06002B4D RID: 11085 RVA: 0x00592281 File Offset: 0x00590481
		public void Capture(CaptureSettings settings)
		{
			this._camera.Capture(settings);
		}

		// Token: 0x06002B4E RID: 11086 RVA: 0x0059228F File Offset: 0x0059048F
		public void DrawTick()
		{
			this._interface.UpdateCameraCountdown();
			this._camera.DrawTick();
		}

		// Token: 0x06002B4F RID: 11087 RVA: 0x005922A7 File Offset: 0x005904A7
		public void Dispose()
		{
			this._camera.Dispose();
		}

		// Token: 0x04005C6C RID: 23660
		public static CaptureManager Instance = new CaptureManager();

		// Token: 0x04005C6D RID: 23661
		private CaptureInterface _interface;

		// Token: 0x04005C6E RID: 23662
		private CaptureCamera _camera;
	}
}
