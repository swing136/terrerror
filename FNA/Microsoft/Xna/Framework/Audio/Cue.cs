using System;

namespace Microsoft.Xna.Framework.Audio
{
	// Token: 0x02000152 RID: 338
	public sealed class Cue : IDisposable
	{
		// Token: 0x1700037E RID: 894
		// (get) Token: 0x060017FF RID: 6143 RVA: 0x0003DA64 File Offset: 0x0003BC64
		public bool IsCreated
		{
			get
			{
				uint num;
				FAudio.FACTCue_GetState(this.handle, out num);
				return (num & 1U) > 0U;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06001800 RID: 6144 RVA: 0x0003DA85 File Offset: 0x0003BC85
		// (set) Token: 0x06001801 RID: 6145 RVA: 0x0003DA8D File Offset: 0x0003BC8D
		public bool IsDisposed { get; private set; }

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06001802 RID: 6146 RVA: 0x0003DA98 File Offset: 0x0003BC98
		public bool IsPaused
		{
			get
			{
				uint num;
				FAudio.FACTCue_GetState(this.handle, out num);
				return (num & 64U) > 0U;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06001803 RID: 6147 RVA: 0x0003DABC File Offset: 0x0003BCBC
		public bool IsPlaying
		{
			get
			{
				uint num;
				FAudio.FACTCue_GetState(this.handle, out num);
				return (num & 8U) > 0U;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06001804 RID: 6148 RVA: 0x0003DAE0 File Offset: 0x0003BCE0
		public bool IsPrepared
		{
			get
			{
				uint num;
				FAudio.FACTCue_GetState(this.handle, out num);
				return (num & 4U) > 0U;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06001805 RID: 6149 RVA: 0x0003DB04 File Offset: 0x0003BD04
		public bool IsPreparing
		{
			get
			{
				uint num;
				FAudio.FACTCue_GetState(this.handle, out num);
				return (num & 2U) > 0U;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06001806 RID: 6150 RVA: 0x0003DB28 File Offset: 0x0003BD28
		public bool IsStopped
		{
			get
			{
				uint num;
				FAudio.FACTCue_GetState(this.handle, out num);
				return (num & 32U) > 0U;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06001807 RID: 6151 RVA: 0x0003DB4C File Offset: 0x0003BD4C
		public bool IsStopping
		{
			get
			{
				uint num;
				FAudio.FACTCue_GetState(this.handle, out num);
				return (num & 16U) > 0U;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06001808 RID: 6152 RVA: 0x0003DB6E File Offset: 0x0003BD6E
		// (set) Token: 0x06001809 RID: 6153 RVA: 0x0003DB76 File Offset: 0x0003BD76
		public string Name { get; private set; }

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x0600180A RID: 6154 RVA: 0x0003DB80 File Offset: 0x0003BD80
		// (remove) Token: 0x0600180B RID: 6155 RVA: 0x0003DBB8 File Offset: 0x0003BDB8
		public event EventHandler<EventArgs> Disposing;

		// Token: 0x0600180C RID: 6156 RVA: 0x0003DBF0 File Offset: 0x0003BDF0
		internal Cue(IntPtr cue, string name, SoundBank soundBank)
		{
			this.handle = cue;
			this.Name = name;
			this.bank = soundBank;
			this.selfReference = new WeakReference(this, true);
			this.bank.engine.RegisterPointer(this.handle, this.selfReference);
		}

		// Token: 0x0600180D RID: 6157 RVA: 0x0003DC44 File Offset: 0x0003BE44
		~Cue()
		{
			if (!AudioEngine.ProgramExiting)
			{
				if (!this.IsDisposed && this.IsPlaying)
				{
					GC.ReRegisterForFinalize(this);
				}
				else
				{
					this.Dispose(false);
				}
			}
		}

		// Token: 0x0600180E RID: 6158 RVA: 0x0003DC94 File Offset: 0x0003BE94
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600180F RID: 6159 RVA: 0x0003DCA4 File Offset: 0x0003BEA4
		public void Apply3D(AudioListener listener, AudioEmitter emitter)
		{
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			if (emitter == null)
			{
				throw new ArgumentNullException("emitter");
			}
			emitter.emitterData.ChannelCount = this.bank.dspSettings.SrcChannelCount;
			emitter.emitterData.CurveDistanceScaler = float.MaxValue;
			FAudio.FACT3DCalculate(this.bank.engine.handle3D, ref listener.listenerData, ref emitter.emitterData, ref this.bank.dspSettings);
			FAudio.FACT3DApply(ref this.bank.dspSettings, this.handle);
		}

		// Token: 0x06001810 RID: 6160 RVA: 0x0003DD3C File Offset: 0x0003BF3C
		public float GetVariable(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			ushort num = FAudio.FACTCue_GetVariableIndex(this.handle, name);
			if (num == 65535)
			{
				throw new InvalidOperationException("Invalid variable name!");
			}
			float result;
			FAudio.FACTCue_GetVariable(this.handle, num, out result);
			return result;
		}

		// Token: 0x06001811 RID: 6161 RVA: 0x0003DD8C File Offset: 0x0003BF8C
		public void Pause()
		{
			FAudio.FACTCue_Pause(this.handle, 1);
		}

		// Token: 0x06001812 RID: 6162 RVA: 0x0003DD9B File Offset: 0x0003BF9B
		public void Play()
		{
			FAudio.FACTCue_Play(this.handle);
		}

		// Token: 0x06001813 RID: 6163 RVA: 0x0003DDA9 File Offset: 0x0003BFA9
		public void Resume()
		{
			FAudio.FACTCue_Pause(this.handle, 0);
		}

		// Token: 0x06001814 RID: 6164 RVA: 0x0003DDB8 File Offset: 0x0003BFB8
		public void SetVariable(string name, float value)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			ushort num = FAudio.FACTCue_GetVariableIndex(this.handle, name);
			if (num == 65535)
			{
				throw new InvalidOperationException("Invalid variable name!");
			}
			FAudio.FACTCue_SetVariable(this.handle, num, value);
		}

		// Token: 0x06001815 RID: 6165 RVA: 0x0003DE06 File Offset: 0x0003C006
		public void Stop(AudioStopOptions options)
		{
			FAudio.FACTCue_Stop(this.handle, (options == AudioStopOptions.Immediate) ? 1U : 0U);
		}

		// Token: 0x06001816 RID: 6166 RVA: 0x0003DE18 File Offset: 0x0003C018
		internal void OnCueDestroyed()
		{
			this.IsDisposed = true;
			this.handle = IntPtr.Zero;
			this.selfReference = null;
		}

		// Token: 0x06001817 RID: 6167 RVA: 0x0003DE34 File Offset: 0x0003C034
		private void Dispose(bool disposing)
		{
			object gcSync = this.bank.engine.gcSync;
			lock (gcSync)
			{
				if (!this.IsDisposed)
				{
					if (this.Disposing != null)
					{
						this.Disposing(this, null);
					}
					if (!this.bank.engine.IsDisposed)
					{
						FAudio.FACTCue_Destroy(this.handle);
					}
					this.OnCueDestroyed();
				}
			}
		}

		// Token: 0x04000B04 RID: 2820
		private IntPtr handle;

		// Token: 0x04000B05 RID: 2821
		private SoundBank bank;

		// Token: 0x04000B06 RID: 2822
		private WeakReference selfReference;
	}
}
