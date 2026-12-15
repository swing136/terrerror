using System;

namespace Microsoft.Xna.Framework.Audio
{
	// Token: 0x0200015A RID: 346
	public class SoundBank : IDisposable
	{
		// Token: 0x17000391 RID: 913
		// (get) Token: 0x0600184F RID: 6223 RVA: 0x0003E85E File Offset: 0x0003CA5E
		// (set) Token: 0x06001850 RID: 6224 RVA: 0x0003E866 File Offset: 0x0003CA66
		public bool IsDisposed { get; private set; }

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06001851 RID: 6225 RVA: 0x0003E870 File Offset: 0x0003CA70
		public bool IsInUse
		{
			get
			{
				uint num;
				FAudio.FACTSoundBank_GetState(this.handle, out num);
				return (num & 128U) > 0U;
			}
		}

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x06001852 RID: 6226 RVA: 0x0003E898 File Offset: 0x0003CA98
		// (remove) Token: 0x06001853 RID: 6227 RVA: 0x0003E8D0 File Offset: 0x0003CAD0
		public event EventHandler<EventArgs> Disposing;

		// Token: 0x06001854 RID: 6228 RVA: 0x0003E908 File Offset: 0x0003CB08
		public SoundBank(AudioEngine audioEngine, string filename)
		{
			if (audioEngine == null)
			{
				throw new ArgumentNullException("audioEngine");
			}
			if (string.IsNullOrEmpty(filename))
			{
				throw new ArgumentNullException("filename");
			}
			IntPtr value;
			IntPtr intPtr = TitleContainer.ReadToPointer(filename, out value);
			FAudio.FACTAudioEngine_CreateSoundBank(audioEngine.handle, intPtr, (uint)((int)value), 0U, 0U, out this.handle);
			FNAPlatform.FreeFilePointer(intPtr);
			this.engine = audioEngine;
			this.selfReference = new WeakReference(this, true);
			this.dspSettings = default(FAudio.F3DAUDIO_DSP_SETTINGS);
			this.dspSettings.SrcChannelCount = 1U;
			this.dspSettings.DstChannelCount = (uint)this.engine.channels;
			this.dspSettings.pMatrixCoefficients = FNAPlatform.Malloc((int)(4U * this.dspSettings.SrcChannelCount * this.dspSettings.DstChannelCount));
			this.engine.RegisterPointer(this.handle, this.selfReference);
			this.IsDisposed = false;
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x0003E9FC File Offset: 0x0003CBFC
		~SoundBank()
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

		// Token: 0x06001856 RID: 6230 RVA: 0x0003EA4C File Offset: 0x0003CC4C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x0003EA5C File Offset: 0x0003CC5C
		protected void Dispose(bool disposing)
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
						FAudio.FACTSoundBank_Destroy(this.handle);
					}
					this.OnSoundBankDestroyed();
				}
			}
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x0003EAD8 File Offset: 0x0003CCD8
		public Cue GetCue(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			ushort num = FAudio.FACTSoundBank_GetCueIndex(this.handle, name);
			if (num == 65535)
			{
				throw new InvalidOperationException("Invalid cue name!");
			}
			IntPtr cue;
			FAudio.FACTSoundBank_Prepare(this.handle, num, 0U, 0, out cue);
			return new Cue(cue, name, this);
		}

		// Token: 0x06001859 RID: 6233 RVA: 0x0003EB34 File Offset: 0x0003CD34
		public void PlayCue(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			ushort num = FAudio.FACTSoundBank_GetCueIndex(this.handle, name);
			if (num == 65535)
			{
				throw new InvalidOperationException("Invalid cue name!");
			}
			FAudio.FACTSoundBank_Play(this.handle, num, 0U, 0, IntPtr.Zero);
		}

		// Token: 0x0600185A RID: 6234 RVA: 0x0003EB88 File Offset: 0x0003CD88
		public void PlayCue(string name, AudioListener listener, AudioEmitter emitter)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			if (emitter == null)
			{
				throw new ArgumentNullException("emitter");
			}
			ushort num = FAudio.FACTSoundBank_GetCueIndex(this.handle, name);
			if (num == 65535)
			{
				throw new InvalidOperationException("Invalid cue name!");
			}
			emitter.emitterData.ChannelCount = this.dspSettings.SrcChannelCount;
			emitter.emitterData.CurveDistanceScaler = float.MaxValue;
			FAudio.FACT3DCalculate(this.engine.handle3D, ref listener.listenerData, ref emitter.emitterData, ref this.dspSettings);
			FAudio.FACTSoundBank_Play3D(this.handle, num, 0U, 0, ref this.dspSettings, IntPtr.Zero);
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x0003EC48 File Offset: 0x0003CE48
		internal void OnSoundBankDestroyed()
		{
			this.IsDisposed = true;
			this.handle = IntPtr.Zero;
			this.selfReference = null;
			if (this.dspSettings.pMatrixCoefficients != IntPtr.Zero)
			{
				FNAPlatform.Free(this.dspSettings.pMatrixCoefficients);
				this.dspSettings.pMatrixCoefficients = IntPtr.Zero;
			}
		}

		// Token: 0x04000B1C RID: 2844
		internal AudioEngine engine;

		// Token: 0x04000B1D RID: 2845
		internal FAudio.F3DAUDIO_DSP_SETTINGS dspSettings;

		// Token: 0x04000B1E RID: 2846
		private IntPtr handle;

		// Token: 0x04000B1F RID: 2847
		private WeakReference selfReference;
	}
}
