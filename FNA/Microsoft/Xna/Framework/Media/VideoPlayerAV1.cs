using System;
using System.Diagnostics;
using System.IO;
using Dav1dfile;
using Microsoft.Xna.Framework.Graphics;
using SDL3;

namespace Microsoft.Xna.Framework.Media
{
	// Token: 0x02000059 RID: 89
	internal class VideoPlayerAV1 : BaseYUVPlayer, IVideoPlayerCodec, IDisposable
	{
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x000213CB File Offset: 0x0001F5CB
		// (set) Token: 0x06000FA0 RID: 4000 RVA: 0x000213D3 File Offset: 0x0001F5D3
		public bool IsLooped { get; set; }

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000FA1 RID: 4001 RVA: 0x000213DC File Offset: 0x0001F5DC
		// (set) Token: 0x06000FA2 RID: 4002 RVA: 0x000213DF File Offset: 0x0001F5DF
		public bool IsMuted
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000FA3 RID: 4003 RVA: 0x000213E1 File Offset: 0x0001F5E1
		public TimeSpan PlayPosition
		{
			get
			{
				return this.timer.Elapsed;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x000213EE File Offset: 0x0001F5EE
		// (set) Token: 0x06000FA5 RID: 4005 RVA: 0x000213F6 File Offset: 0x0001F5F6
		public MediaState State { get; private set; }

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000FA6 RID: 4006 RVA: 0x000213FF File Offset: 0x0001F5FF
		// (set) Token: 0x06000FA7 RID: 4007 RVA: 0x00021407 File Offset: 0x0001F607
		public Video Video { get; private set; }

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000FA8 RID: 4008 RVA: 0x00021410 File Offset: 0x0001F610
		// (set) Token: 0x06000FA9 RID: 4009 RVA: 0x00021417 File Offset: 0x0001F617
		public float Volume
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x00021419 File Offset: 0x0001F619
		public VideoPlayerAV1()
		{
			this.IsLooped = false;
			this.IsMuted = true;
			this.State = MediaState.Stopped;
			this.Volume = 0f;
			this.timer = new Stopwatch();
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x0002144C File Offset: 0x0001F64C
		public override void Dispose()
		{
			if (base.IsDisposed)
			{
				return;
			}
			this.Stop();
			base.Dispose();
			if (this.context != IntPtr.Zero)
			{
				Bindings.df_close(this.context);
			}
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x00021480 File Offset: 0x0001F680
		public Texture2D GetTexture()
		{
			base.checkDisposed();
			if (this.Video == null)
			{
				throw new InvalidOperationException();
			}
			if (this.State == MediaState.Stopped || this.context == IntPtr.Zero)
			{
				return this.videoTexture[0].RenderTarget as Texture2D;
			}
			int num = (int)(this.timer.Elapsed.TotalMilliseconds / (1000.0 / this.fps));
			if (num > this.currentFrame)
			{
				if (this.DecodeAndUpdateFrame(num - this.currentFrame) || this.currentFrame == -1)
				{
					float num2;
					if (this.bitsPerPixel == 12)
					{
						num2 = 16f;
					}
					else if (this.bitsPerPixel == 10)
					{
						num2 = 64f;
					}
					else
					{
						num2 = 1f;
					}
					this.shaderProgram.Parameters["RescaleFactor"].SetValue(new Vector4(num2, num2, num2, 1f));
					base.GL_pushState();
					this.currentDevice.DrawPrimitives(PrimitiveType.TriangleStrip, 0, 2);
					base.GL_popState();
				}
				this.currentFrame = num;
			}
			if (Bindings.df_eos(this.context) == 1)
			{
				if (this.Video.needsDurationHack)
				{
					this.Video.Duration = this.timer.Elapsed;
				}
				this.timer.Stop();
				this.timer.Reset();
				Bindings.df_reset(this.context);
				if (this.IsLooped)
				{
					this.currentFrame = -1;
					this.timer.Start();
				}
				else
				{
					this.State = MediaState.Stopped;
				}
			}
			return this.videoTexture[0].RenderTarget as Texture2D;
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x0002161C File Offset: 0x0001F81C
		public void Play(Video video)
		{
			base.checkDisposed();
			this.Video = video;
			this.Video.parent = this;
			if (this.context != IntPtr.Zero)
			{
				Bindings.df_close(this.context);
				this.context = IntPtr.Zero;
			}
			if (this.Video.needsDurationHack)
			{
				this.Video.Duration = TimeSpan.MaxValue;
			}
			int num = Bindings.df_fopen(this.Video.handle, out this.context);
			if (this.context == IntPtr.Zero || num == 0)
			{
				throw new FileNotFoundException(this.Video.handle);
			}
			int num2;
			int num3;
			Bindings.PixelLayout pixelLayout;
			try
			{
				byte b;
				Bindings.df_videoinfo2(this.context, out num2, out num3, out pixelLayout, out b);
				if (b == 2)
				{
					this.bitsPerPixel = 12;
				}
				else if (b == 1)
				{
					this.bitsPerPixel = 10;
				}
				else
				{
					this.bitsPerPixel = 8;
				}
				if (Bindings.df_guessframerate(this.context, out this.fps) == 0)
				{
					this.fps = (double)this.Video.FramesPerSecond;
				}
			}
			catch
			{
				Bindings.df_videoinfo(this.context, out num2, out num3, out pixelLayout);
				this.bitsPerPixel = 8;
				this.fps = (double)this.Video.FramesPerSecond;
			}
			int uvWidth;
			int uvHeight;
			switch (pixelLayout)
			{
			case Bindings.PixelLayout.I420:
				uvWidth = num2 / 2;
				uvHeight = num3 / 2;
				break;
			case Bindings.PixelLayout.I422:
				uvWidth = num2 / 2;
				uvHeight = num3;
				break;
			case Bindings.PixelLayout.I444:
				uvWidth = num2;
				uvHeight = num3;
				break;
			default:
				throw new NotSupportedException("Unsupported pixel layout in AV1 file");
			}
			if (this.Video.Width != num2 || this.Video.Height != num3)
			{
				throw new InvalidOperationException("XNB/OGV width/height mismatch! Width: " + this.Video.Width.ToString() + " Height: " + this.Video.Height.ToString());
			}
			if (this.fps == 0.0)
			{
				throw new InvalidOperationException("Framerate not present in header or manually specified");
			}
			if (Math.Abs((double)this.Video.FramesPerSecond - this.fps) >= 1.0)
			{
				throw new InvalidOperationException("XNB/OGV framesPerSecond mismatch! FPS: " + this.Video.FramesPerSecond.ToString());
			}
			if (this.State != MediaState.Stopped)
			{
				return;
			}
			this.State = MediaState.Playing;
			this.currentFrame = -1;
			if (this.currentDevice != this.Video.GraphicsDevice)
			{
				base.GL_dispose();
				this.currentDevice = this.Video.GraphicsDevice;
				base.GL_initialize(Resources.YUVToRGBAEffectR);
			}
			RenderTargetBinding renderTargetBinding = this.videoTexture[0];
			this.videoTexture[0] = new RenderTargetBinding(new RenderTarget2D(this.currentDevice, num2, num3, false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.PreserveContents));
			if (renderTargetBinding.RenderTarget != null)
			{
				renderTargetBinding.RenderTarget.Dispose();
			}
			base.GL_setupTextures(num2, num3, uvWidth, uvHeight, (this.bitsPerPixel > 8) ? SurfaceFormat.UShortEXT : SurfaceFormat.ByteEXT);
			this.timer.Start();
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x00021914 File Offset: 0x0001FB14
		public void Stop()
		{
			base.checkDisposed();
			if (this.State == MediaState.Stopped)
			{
				return;
			}
			this.State = MediaState.Stopped;
			this.timer.Stop();
			this.timer.Reset();
			Bindings.df_reset(this.context);
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x0002194D File Offset: 0x0001FB4D
		public void Pause()
		{
			base.checkDisposed();
			if (this.State != MediaState.Playing)
			{
				return;
			}
			this.State = MediaState.Paused;
			this.timer.Stop();
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x00021971 File Offset: 0x0001FB71
		public void Resume()
		{
			base.checkDisposed();
			if (this.State != MediaState.Paused)
			{
				return;
			}
			this.State = MediaState.Playing;
			this.timer.Start();
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x00021995 File Offset: 0x0001FB95
		public void SetAudioTrackEXT(int track)
		{
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x00021997 File Offset: 0x0001FB97
		public void SetVideoTrackEXT(int track)
		{
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x0002199C File Offset: 0x0001FB9C
		private bool DecodeAndUpdateFrame(int frameCount = 1)
		{
			byte[] array = null;
			byte[] array2 = null;
			IntPtr data;
			IntPtr data2;
			IntPtr data3;
			uint length;
			uint length2;
			uint stride;
			uint stride2;
			if (Bindings.df_readvideo(this.context, frameCount, out data, out data2, out data3, out length, out length2, out stride, out stride2) != 1)
			{
				return false;
			}
			this.UploadDataToTexture(this.yuvTextures[0], data, length, stride, ref array);
			this.UploadDataToTexture(this.yuvTextures[1], data2, length2, stride2, ref array2);
			this.UploadDataToTexture(this.yuvTextures[2], data3, length2, stride2, ref array2);
			return true;
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x00021A10 File Offset: 0x0001FC10
		private unsafe void UploadDataToTexture(Texture2D texture, IntPtr data, uint length, uint stride, ref byte[] scratchBuffer)
		{
			int width = texture.Width;
			int height = texture.Height;
			int num = Math.Min((int)(length / stride), height);
			int num2 = (this.bitsPerPixel > 8) ? 2 : 1;
			int num3 = num2 * width;
			if ((long)width == (long)((ulong)stride))
			{
				texture.SetDataPointerEXT(0, new Rectangle?(new Rectangle(0, 0, width, num)), data, (int)length);
				return;
			}
			Array.Resize<byte>(ref scratchBuffer, width * num * num2);
			byte[] array;
			byte* value;
			if ((array = scratchBuffer) == null || array.Length == 0)
			{
				value = null;
			}
			else
			{
				value = &array[0];
			}
			for (int i = 0; i < num; i++)
			{
				SDL.SDL_memcpy((IntPtr)((void*)value) + num3 * i, data + (int)((ulong)stride * (ulong)((long)i)), (UIntPtr)((ulong)((long)num3)));
			}
			texture.SetDataPointerEXT(0, null, (IntPtr)((void*)value), scratchBuffer.Length);
			array = null;
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x00021AF0 File Offset: 0x0001FCF0
		internal static VideoPlayer.VideoInfo ReadInfo(string fileName)
		{
			IntPtr intPtr;
			Bindings.df_fopen(fileName, out intPtr);
			int width;
			int height;
			Bindings.PixelLayout pixelLayout;
			byte b;
			Bindings.df_videoinfo2(intPtr, out width, out height, out pixelLayout, out b);
			double num;
			if (Bindings.df_guessframerate(intPtr, out num) == 0)
			{
				num = 0.0;
			}
			Bindings.df_close(intPtr);
			return new VideoPlayer.VideoInfo
			{
				fps = num,
				width = width,
				height = height
			};
		}

		// Token: 0x04000634 RID: 1588
		private Stopwatch timer;

		// Token: 0x04000635 RID: 1589
		private IntPtr context;

		// Token: 0x04000636 RID: 1590
		private int bitsPerPixel;

		// Token: 0x04000637 RID: 1591
		private int currentFrame;

		// Token: 0x04000638 RID: 1592
		private double fps;
	}
}
