using System;
using System.IO;
using MonoGame.Utilities;

namespace Microsoft.Xna.Framework.Audio
{
	// Token: 0x0200015E RID: 350
	public class WaveBank : IDisposable
	{
		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06001894 RID: 6292 RVA: 0x0004002C File Offset: 0x0003E22C
		// (set) Token: 0x06001895 RID: 6293 RVA: 0x00040034 File Offset: 0x0003E234
		public bool IsDisposed { get; private set; }

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06001896 RID: 6294 RVA: 0x00040040 File Offset: 0x0003E240
		public bool IsPrepared
		{
			get
			{
				uint num;
				FAudio.FACTWaveBank_GetState(this.handle, out num);
				return (num & 4U) > 0U;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06001897 RID: 6295 RVA: 0x00040064 File Offset: 0x0003E264
		public bool IsInUse
		{
			get
			{
				uint num;
				FAudio.FACTWaveBank_GetState(this.handle, out num);
				return (num & 128U) > 0U;
			}
		}

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x06001898 RID: 6296 RVA: 0x0004008C File Offset: 0x0003E28C
		// (remove) Token: 0x06001899 RID: 6297 RVA: 0x000400C4 File Offset: 0x0003E2C4
		public event EventHandler<EventArgs> Disposing;

		// Token: 0x0600189A RID: 6298 RVA: 0x000400FC File Offset: 0x0003E2FC
		public WaveBank(AudioEngine audioEngine, string nonStreamingWaveBankFilename)
		{
			if (audioEngine == null)
			{
				throw new ArgumentNullException("audioEngine");
			}
			if (string.IsNullOrEmpty(nonStreamingWaveBankFilename))
			{
				throw new ArgumentNullException("nonStreamingWaveBankFilename");
			}
			this.bankData = TitleContainer.ReadToPointer(nonStreamingWaveBankFilename, out this.bankDataLen);
			FAudio.FACTAudioEngine_CreateInMemoryWaveBank(audioEngine.handle, this.bankData, (uint)((int)this.bankDataLen), 0U, 0U, out this.handle);
			this.engine = audioEngine;
			this.selfReference = new WeakReference(this, true);
			this.engine.RegisterPointer(this.handle, this.selfReference);
			this.IsDisposed = false;
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x0004019C File Offset: 0x0003E39C
		public WaveBank(AudioEngine audioEngine, string streamingWaveBankFilename, int offset, short packetsize)
		{
			if (audioEngine == null)
			{
				throw new ArgumentNullException("audioEngine");
			}
			if (string.IsNullOrEmpty(streamingWaveBankFilename))
			{
				throw new ArgumentNullException("streamingWaveBankFilename");
			}
			string text = FileHelpers.NormalizeFilePathSeparators(streamingWaveBankFilename);
			if (!Path.IsPathRooted(text))
			{
				text = Path.Combine(TitleLocation.Path, text);
			}
			this.bankData = FAudio.FAudio_fopen(text);
			FAudio.FACTStreamingParameters factstreamingParameters = default(FAudio.FACTStreamingParameters);
			factstreamingParameters.file = this.bankData;
			FAudio.FACTAudioEngine_CreateStreamingWaveBank(audioEngine.handle, ref factstreamingParameters, out this.handle);
			this.engine = audioEngine;
			this.selfReference = new WeakReference(this, true);
			this.engine.RegisterPointer(this.handle, this.selfReference);
			this.IsDisposed = false;
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x00040254 File Offset: 0x0003E454
		~WaveBank()
		{
			if (!AudioEngine.ProgramExiting)
			{
				if (!this.IsDisposed && this.IsInUse)
				{
					GC.ReRegisterForFinalize(this);
				}
				else
				{
					this.Dispose(false);
				}
			}
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x000402A4 File Offset: 0x0003E4A4
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x000402B4 File Offset: 0x0003E4B4
		protected virtual void Dispose(bool disposing)
		{
			object gcSync = this.engine.gcSync;
			lock (gcSync)
			{
				if (!this.IsDisposed)
				{
					if (this.Disposing != null)
					{
						this.Disposing(this, null);
					}
					if (!this.engine.IsDisposed)
					{
						FAudio.FACTWaveBank_Destroy(this.handle);
					}
					this.OnWaveBankDestroyed();
				}
			}
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x00040330 File Offset: 0x0003E530
		internal void OnWaveBankDestroyed()
		{
			this.IsDisposed = true;
			if (this.bankData != IntPtr.Zero)
			{
				if (this.bankDataLen != IntPtr.Zero)
				{
					FNAPlatform.FreeFilePointer(this.bankData);
					this.bankDataLen = IntPtr.Zero;
				}
				else
				{
					FAudio.FAudio_close(this.bankData);
				}
				this.bankData = IntPtr.Zero;
			}
			this.handle = IntPtr.Zero;
			this.selfReference = null;
		}

		// Token: 0x04000B3F RID: 2879
		private IntPtr handle;

		// Token: 0x04000B40 RID: 2880
		private AudioEngine engine;

		// Token: 0x04000B41 RID: 2881
		private WeakReference selfReference;

		// Token: 0x04000B42 RID: 2882
		private IntPtr bankData;

		// Token: 0x04000B43 RID: 2883
		private IntPtr bankDataLen;
	}
}
