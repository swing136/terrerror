using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;

namespace Microsoft.Xna.Framework.Media
{
	// Token: 0x0200005A RID: 90
	internal sealed class VideoPlayerTheora : BaseYUVPlayer, IVideoPlayerCodec, IDisposable
	{
		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000FB6 RID: 4022 RVA: 0x00021B52 File Offset: 0x0001FD52
		// (set) Token: 0x06000FB7 RID: 4023 RVA: 0x00021B5A File Offset: 0x0001FD5A
		public bool IsLooped { get; set; }

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x00021B63 File Offset: 0x0001FD63
		// (set) Token: 0x06000FB9 RID: 4025 RVA: 0x00021B6B File Offset: 0x0001FD6B
		public bool IsMuted
		{
			get
			{
				return this.backing_ismuted;
			}
			set
			{
				this.backing_ismuted = value;
				this.UpdateVolume();
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000FBA RID: 4026 RVA: 0x00021B7A File Offset: 0x0001FD7A
		public TimeSpan PlayPosition
		{
			get
			{
				return this.timer.Elapsed;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000FBB RID: 4027 RVA: 0x00021B87 File Offset: 0x0001FD87
		// (set) Token: 0x06000FBC RID: 4028 RVA: 0x00021B8F File Offset: 0x0001FD8F
		public MediaState State { get; private set; }

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x00021B98 File Offset: 0x0001FD98
		// (set) Token: 0x06000FBE RID: 4030 RVA: 0x00021BA0 File Offset: 0x0001FDA0
		public Video Video { get; private set; }

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000FBF RID: 4031 RVA: 0x00021BA9 File Offset: 0x0001FDA9
		// (set) Token: 0x06000FC0 RID: 4032 RVA: 0x00021BB1 File Offset: 0x0001FDB1
		public float Volume
		{
			get
			{
				return this.backing_volume;
			}
			set
			{
				if (value > 1f)
				{
					this.backing_volume = 1f;
				}
				else if (value < 0f)
				{
					this.backing_volume = 0f;
				}
				else
				{
					this.backing_volume = value;
				}
				this.UpdateVolume();
			}
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x00021BEC File Offset: 0x0001FDEC
		private void UpdateVolume()
		{
			if (this.audioStream == null)
			{
				return;
			}
			if (this.IsMuted)
			{
				this.audioStream.Volume = 0f;
				return;
			}
			this.audioStream.Volume = this.Volume * (1f / SoundEffect.MasterVolume);
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x00021C38 File Offset: 0x0001FE38
		public VideoPlayerTheora()
		{
			this.IsLooped = false;
			this.IsMuted = false;
			this.State = MediaState.Stopped;
			this.Volume = 1f;
			this.timer = new Stopwatch();
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x00021C88 File Offset: 0x0001FE88
		public override void Dispose()
		{
			if (base.IsDisposed)
			{
				return;
			}
			this.Stop();
			base.Dispose();
			if (this.audioStream != null)
			{
				this.audioStream.Dispose();
				this.audioStream = null;
			}
			if (this.yuvData != IntPtr.Zero)
			{
				FNAPlatform.Free(this.yuvData);
				this.yuvData = IntPtr.Zero;
			}
			if (this.theora != IntPtr.Zero)
			{
				Theorafile.tf_close(ref this.theora);
			}
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x00021D10 File Offset: 0x0001FF10
		public Texture2D GetTexture()
		{
			base.checkDisposed();
			if (this.Video == null)
			{
				throw new InvalidOperationException();
			}
			if (this.State == MediaState.Stopped || this.theora == IntPtr.Zero || Theorafile.tf_hasvideo(this.theora) == 0)
			{
				return this.videoTexture[0].RenderTarget as Texture2D;
			}
			int num = (int)(this.timer.Elapsed.TotalMilliseconds / (1000.0 / this.fps));
			if (num > this.currentFrame)
			{
				if (Theorafile.tf_readvideo(this.theora, this.yuvData, num - this.currentFrame) == 1 || this.currentFrame == -1)
				{
					this.UpdateTexture();
				}
				this.currentFrame = num;
			}
			bool flag = Theorafile.tf_eos(this.theora) == 1;
			if (this.audioStream != null)
			{
				flag &= (this.audioStream.PendingBufferCount == 0);
			}
			if (flag)
			{
				if (this.Video.needsDurationHack)
				{
					this.Video.Duration = this.timer.Elapsed;
				}
				this.timer.Stop();
				this.timer.Reset();
				if (this.audioStream != null)
				{
					this.audioStream.Stop();
					this.audioStream.Dispose();
					this.audioStream = null;
				}
				Theorafile.tf_reset(this.theora);
				if (this.IsLooped)
				{
					this.InitializeTheoraStream();
					this.timer.Start();
					if (this.audioStream != null)
					{
						this.audioStream.Play();
					}
				}
				else
				{
					this.State = MediaState.Stopped;
				}
			}
			return this.videoTexture[0].RenderTarget as Texture2D;
		}

		// Token: 0x06000FC5 RID: 4037 RVA: 0x00021EB4 File Offset: 0x000200B4
		public void Play(Video video)
		{
			base.checkDisposed();
			this.Video = video;
			this.Video.parent = this;
			if (this.theora != IntPtr.Zero)
			{
				Theorafile.tf_close(ref this.theora);
				this.theora = IntPtr.Zero;
			}
			if (this.Video.needsDurationHack)
			{
				this.Video.Duration = TimeSpan.MaxValue;
			}
			Theorafile.tf_fopen(this.Video.handle, out this.theora);
			if (this.theora == IntPtr.Zero)
			{
				throw new FileNotFoundException(this.Video.handle);
			}
			int num;
			int num2;
			Theorafile.th_pixel_fmt th_pixel_fmt;
			Theorafile.tf_videoinfo(this.theora, out num, out num2, out this.fps, out th_pixel_fmt);
			int num3;
			int num4;
			if (th_pixel_fmt == Theorafile.th_pixel_fmt.TH_PF_420)
			{
				num3 = num / 2;
				num4 = num2 / 2;
			}
			else if (th_pixel_fmt == Theorafile.th_pixel_fmt.TH_PF_422)
			{
				num3 = num / 2;
				num4 = num2;
			}
			else
			{
				if (th_pixel_fmt != Theorafile.th_pixel_fmt.TH_PF_444)
				{
					throw new NotSupportedException("Unrecognized YUV format!");
				}
				num3 = num;
				num4 = num2;
			}
			if (this.Video.Width != num || this.Video.Height != num2)
			{
				throw new InvalidOperationException("XNB/OGV width/height mismatch! Width: " + this.Video.Width.ToString() + " Height: " + this.Video.Height.ToString());
			}
			if (Math.Abs((double)this.Video.FramesPerSecond - this.fps) >= 1.0)
			{
				throw new InvalidOperationException("XNB/OGV framesPerSecond mismatch! FPS: " + this.Video.FramesPerSecond.ToString());
			}
			if (this.Video.audioTrack >= 0)
			{
				this.SetAudioTrackEXT(this.Video.audioTrack);
			}
			if (this.Video.videoTrack >= 0)
			{
				this.SetVideoTrackEXT(this.Video.videoTrack);
			}
			if (this.State != MediaState.Stopped)
			{
				return;
			}
			this.State = MediaState.Playing;
			if (this.yuvData != IntPtr.Zero)
			{
				FNAPlatform.Free(this.yuvData);
			}
			this.yuvDataLen = num * num2 + num3 * num4 * 2;
			this.yuvData = FNAPlatform.Malloc(this.yuvDataLen);
			this.InitializeTheoraStream();
			if (Theorafile.tf_hasvideo(this.theora) == 1)
			{
				if (this.currentDevice != this.Video.GraphicsDevice)
				{
					base.GL_dispose();
					this.currentDevice = this.Video.GraphicsDevice;
					base.GL_initialize(Resources.YUVToRGBAEffect);
				}
				RenderTargetBinding renderTargetBinding = this.videoTexture[0];
				this.videoTexture[0] = new RenderTargetBinding(new RenderTarget2D(this.currentDevice, num, num2, false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.PreserveContents));
				if (renderTargetBinding.RenderTarget != null)
				{
					renderTargetBinding.RenderTarget.Dispose();
				}
				base.GL_setupTextures(num, num2, num3, num4, SurfaceFormat.Alpha8);
			}
			this.timer.Start();
			if (this.audioStream != null)
			{
				this.audioStream.Play();
			}
		}

		// Token: 0x06000FC6 RID: 4038 RVA: 0x00022194 File Offset: 0x00020394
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
			if (this.audioStream != null)
			{
				this.audioStream.Stop();
				this.audioStream.Dispose();
				this.audioStream = null;
			}
			Theorafile.tf_reset(this.theora);
		}

		// Token: 0x06000FC7 RID: 4039 RVA: 0x000221FD File Offset: 0x000203FD
		public void Pause()
		{
			base.checkDisposed();
			if (this.State != MediaState.Playing)
			{
				return;
			}
			this.State = MediaState.Paused;
			this.timer.Stop();
			if (this.audioStream != null)
			{
				this.audioStream.Pause();
			}
		}

		// Token: 0x06000FC8 RID: 4040 RVA: 0x00022234 File Offset: 0x00020434
		public void Resume()
		{
			base.checkDisposed();
			if (this.State != MediaState.Paused)
			{
				return;
			}
			this.State = MediaState.Playing;
			this.timer.Start();
			if (this.audioStream != null)
			{
				this.audioStream.Resume();
			}
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x0002226B File Offset: 0x0002046B
		public void SetAudioTrackEXT(int track)
		{
			if (this.theora != IntPtr.Zero)
			{
				Theorafile.tf_setaudiotrack(this.theora, track);
			}
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x0002228C File Offset: 0x0002048C
		public void SetVideoTrackEXT(int track)
		{
			if (this.theora != IntPtr.Zero)
			{
				Theorafile.tf_setvideotrack(this.theora, track);
			}
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x000222B0 File Offset: 0x000204B0
		private void OnBufferRequest(object sender, EventArgs args)
		{
			int num = Theorafile.tf_readaudio(this.theora, this.audioDataPtr, 8192);
			if (num > 0)
			{
				this.audioStream.SubmitFloatBufferEXT(VideoPlayerTheora.audioData, 0, num);
				return;
			}
			if (Theorafile.tf_eos(this.theora) == 1)
			{
				this.audioStream.BufferNeeded -= this.OnBufferRequest;
			}
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x00022310 File Offset: 0x00020510
		private void UpdateTexture()
		{
			FNA3D.FNA3D_SetTextureDataYUV(this.currentDevice.GLDevice, this.yuvTextures[0].texture, this.yuvTextures[1].texture, this.yuvTextures[2].texture, this.yuvTextures[0].Width, this.yuvTextures[0].Height, this.yuvTextures[1].Width, this.yuvTextures[1].Height, this.yuvData, this.yuvDataLen);
			base.GL_pushState();
			this.currentDevice.DrawPrimitives(PrimitiveType.TriangleStrip, 0, 2);
			base.GL_popState();
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x000223B0 File Offset: 0x000205B0
		private void InitializeTheoraStream()
		{
			while (Theorafile.tf_readvideo(this.theora, this.yuvData, 1) == 0)
			{
			}
			if (Theorafile.tf_hasaudio(this.theora) == 1)
			{
				int channels;
				int sampleRate;
				Theorafile.tf_audioinfo(this.theora, out channels, out sampleRate);
				this.audioStream = new DynamicSoundEffectInstance(sampleRate, (AudioChannels)channels);
				this.audioStream.BufferNeeded += this.OnBufferRequest;
				this.UpdateVolume();
				for (int i = 0; i < 4; i++)
				{
					this.OnBufferRequest(this.audioStream, EventArgs.Empty);
					if (this.audioStream.PendingBufferCount == i)
					{
						break;
					}
				}
			}
			this.currentFrame = -1;
		}

		// Token: 0x06000FCE RID: 4046 RVA: 0x0002244C File Offset: 0x0002064C
		internal static VideoPlayer.VideoInfo ReadInfo(string fileName)
		{
			IntPtr file;
			Theorafile.tf_fopen(fileName, out file);
			int width;
			int height;
			double num;
			Theorafile.th_pixel_fmt th_pixel_fmt;
			Theorafile.tf_videoinfo(file, out width, out height, out num, out th_pixel_fmt);
			Theorafile.tf_close(ref file);
			return new VideoPlayer.VideoInfo
			{
				fps = num,
				width = width,
				height = height
			};
		}

		// Token: 0x0400063A RID: 1594
		private bool backing_ismuted;

		// Token: 0x0400063D RID: 1597
		private float backing_volume;

		// Token: 0x0400063E RID: 1598
		private Stopwatch timer;

		// Token: 0x0400063F RID: 1599
		private IntPtr theora;

		// Token: 0x04000640 RID: 1600
		private double fps;

		// Token: 0x04000641 RID: 1601
		private IntPtr yuvData;

		// Token: 0x04000642 RID: 1602
		private int yuvDataLen;

		// Token: 0x04000643 RID: 1603
		private int currentFrame;

		// Token: 0x04000644 RID: 1604
		private const int AUDIO_BUFFER_SIZE = 8192;

		// Token: 0x04000645 RID: 1605
		private static readonly float[] audioData = new float[8192];

		// Token: 0x04000646 RID: 1606
		private static GCHandle audioHandle = GCHandle.Alloc(VideoPlayerTheora.audioData, GCHandleType.Pinned);

		// Token: 0x04000647 RID: 1607
		private IntPtr audioDataPtr = VideoPlayerTheora.audioHandle.AddrOfPinnedObject();

		// Token: 0x04000648 RID: 1608
		private DynamicSoundEffectInstance audioStream;
	}
}
