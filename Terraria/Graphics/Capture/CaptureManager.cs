using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Testing;

namespace Terraria.Graphics.Capture
{
	// Token: 0x0200047C RID: 1148
	public class CaptureManager : IDisposable
	{
		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06002C53 RID: 11347 RVA: 0x0059CF23 File Offset: 0x0059B123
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

		// Token: 0x06002C54 RID: 11348 RVA: 0x0059CF4C File Offset: 0x0059B14C
		public CaptureManager()
		{
			this._interface = new CaptureInterface();
			if (!Main.dedServ)
			{
				this._camera = new CaptureCamera(Main.instance.GraphicsDevice);
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06002C55 RID: 11349 RVA: 0x0059CF7B File Offset: 0x0059B17B
		// (set) Token: 0x06002C56 RID: 11350 RVA: 0x0059CF88 File Offset: 0x0059B188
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

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06002C57 RID: 11351 RVA: 0x0059CFAC File Offset: 0x0059B1AC
		public bool UsingMap
		{
			get
			{
				return this.Active && this._interface.UsingMap();
			}
		}

		// Token: 0x06002C58 RID: 11352 RVA: 0x0059CFC3 File Offset: 0x0059B1C3
		public void Scrolling()
		{
			this._interface.Scrolling();
		}

		// Token: 0x06002C59 RID: 11353 RVA: 0x0059CFD0 File Offset: 0x0059B1D0
		public void Update(CaptureInterface.SelectionContext context)
		{
			this._interface.Update(context);
		}

		// Token: 0x06002C5A RID: 11354 RVA: 0x0059CFDE File Offset: 0x0059B1DE
		public void Draw(SpriteBatch sb)
		{
			this._interface.Draw(sb);
		}

		// Token: 0x06002C5B RID: 11355 RVA: 0x0059CFEC File Offset: 0x0059B1EC
		public float GetProgress()
		{
			return this._camera.GetProgress();
		}

		// Token: 0x06002C5C RID: 11356 RVA: 0x0059CFFC File Offset: 0x0059B1FC
		public void Capture()
		{
			CaptureSettings settings = new CaptureSettings
			{
				Area = new Rectangle(2660, 100, 1000, 1000),
				UseScaling = false
			};
			this.Capture(settings);
		}

		// Token: 0x06002C5D RID: 11357 RVA: 0x0059D039 File Offset: 0x0059B239
		public void Capture(CaptureSettings settings)
		{
			this._camera.Capture(settings);
		}

		// Token: 0x06002C5E RID: 11358 RVA: 0x0059D047 File Offset: 0x0059B247
		public void DrawTick()
		{
			this._interface.UpdateCameraCountdown();
			this._camera.DrawTick();
		}

		// Token: 0x06002C5F RID: 11359 RVA: 0x0059D05F File Offset: 0x0059B25F
		public void Dispose()
		{
			this._camera.Dispose();
		}

		// Token: 0x04005CFB RID: 23803
		public static CaptureManager Instance = new CaptureManager();

		// Token: 0x04005CFC RID: 23804
		private CaptureInterface _interface;

		// Token: 0x04005CFD RID: 23805
		private CaptureCamera _camera;
	}
}
