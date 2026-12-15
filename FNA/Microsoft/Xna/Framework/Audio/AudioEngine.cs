using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Text;
using ObjCRuntime;

namespace Microsoft.Xna.Framework.Audio
{
	// Token: 0x0200014F RID: 335
	public class AudioEngine : IDisposable
	{
		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060017E4 RID: 6116 RVA: 0x0003D0FF File Offset: 0x0003B2FF
		public ReadOnlyCollection<RendererDetail> RendererDetails
		{
			get
			{
				return new ReadOnlyCollection<RendererDetail>(this.rendererDetails);
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x060017E5 RID: 6117 RVA: 0x0003D10C File Offset: 0x0003B30C
		// (set) Token: 0x060017E6 RID: 6118 RVA: 0x0003D114 File Offset: 0x0003B314
		public bool IsDisposed { get; private set; }

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x060017E7 RID: 6119 RVA: 0x0003D120 File Offset: 0x0003B320
		// (remove) Token: 0x060017E8 RID: 6120 RVA: 0x0003D158 File Offset: 0x0003B358
		public event EventHandler<EventArgs> Disposing;

		// Token: 0x060017E9 RID: 6121 RVA: 0x0003D18D File Offset: 0x0003B38D
		public AudioEngine(string settingsFile) : this(settingsFile, new TimeSpan(0, 0, 0, 0, 250), null)
		{
		}

		// Token: 0x060017EA RID: 6122 RVA: 0x0003D1A8 File Offset: 0x0003B3A8
		public unsafe AudioEngine(string settingsFile, TimeSpan lookAheadTime, string rendererId)
		{
			if (string.IsNullOrEmpty(settingsFile))
			{
				throw new ArgumentNullException("settingsFile");
			}
			FAudio.FACTCreateEngine(0U, out this.handle);
			ushort num;
			FAudio.FACTAudioEngine_GetRendererCount(this.handle, out num);
			if (num == 0)
			{
				FAudio.FACTAudioEngine_Release(this.handle);
				throw new NoAudioHardwareException();
			}
			this.rendererDetails = new RendererDetail[(int)num];
			byte[] array = new byte[510];
			for (ushort num2 = 0; num2 < num; num2 += 1)
			{
				FAudio.FACTRendererDetails factrendererDetails;
				FAudio.FACTAudioEngine_GetRendererDetails(this.handle, num2, out factrendererDetails);
				Marshal.Copy((IntPtr)((void*)(&factrendererDetails.displayName.FixedElementField)), array, 0, array.Length);
				string name = Encoding.Unicode.GetString(array).TrimEnd(new char[1]);
				Marshal.Copy((IntPtr)((void*)(&factrendererDetails.rendererID.FixedElementField)), array, 0, array.Length);
				string id = Encoding.Unicode.GetString(array).TrimEnd(new char[1]);
				this.rendererDetails[(int)num2] = new RendererDetail(name, id);
			}
			IntPtr value;
			IntPtr pGlobalSettingsBuffer = TitleContainer.ReadToPointer(settingsFile, out value);
			FAudio.FACTRuntimeParameters factruntimeParameters = default(FAudio.FACTRuntimeParameters);
			factruntimeParameters.pGlobalSettingsBuffer = pGlobalSettingsBuffer;
			factruntimeParameters.globalSettingsBufferSize = (uint)((int)value);
			factruntimeParameters.globalSettingsFlags = 1U;
			this.xactNotificationFunc = new FAudio.FACTNotificationCallback(AudioEngine.OnXACTNotification);
			factruntimeParameters.fnNotificationCallback = Marshal.GetFunctionPointerForDelegate(this.xactNotificationFunc);
			factruntimeParameters.lookAheadTime = (uint)lookAheadTime.Milliseconds;
			if (!string.IsNullOrEmpty(rendererId))
			{
				factruntimeParameters.pRendererID = Marshal.StringToHGlobalAuto(rendererId);
			}
			if (FAudio.FACTAudioEngine_Initialize(this.handle, ref factruntimeParameters) != 0U)
			{
				throw new InvalidOperationException("Engine initialization failed!");
			}
			if (factruntimeParameters.pRendererID != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(factruntimeParameters.pRendererID);
			}
			this.handle3D = new byte[20];
			FAudio.FACT3DInitialize(this.handle, this.handle3D);
			FAudio.FAudioWaveFormatExtensible faudioWaveFormatExtensible;
			FAudio.FACTAudioEngine_GetFinalMixFormat(this.handle, out faudioWaveFormatExtensible);
			this.channels = faudioWaveFormatExtensible.Format.nChannels;
			this.notificationDesc = default(FAudio.FACTNotificationDescription);
			this.notificationDesc.flags = 1;
			this.notificationDesc.type = 7;
			FAudio.FACTAudioEngine_RegisterNotification(this.handle, ref this.notificationDesc);
			this.notificationDesc.type = 6;
			FAudio.FACTAudioEngine_RegisterNotification(this.handle, ref this.notificationDesc);
			this.notificationDesc.type = 4;
			FAudio.FACTAudioEngine_RegisterNotification(this.handle, ref this.notificationDesc);
		}

		// Token: 0x060017EB RID: 6123 RVA: 0x0003D424 File Offset: 0x0003B624
		static AudioEngine()
		{
			AppDomain.CurrentDomain.ProcessExit += AudioEngine.ProgramExit;
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x0003D45C File Offset: 0x0003B65C
		~AudioEngine()
		{
			this.Dispose(false);
		}

		// Token: 0x060017ED RID: 6125 RVA: 0x0003D48C File Offset: 0x0003B68C
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060017EE RID: 6126 RVA: 0x0003D49C File Offset: 0x0003B69C
		public AudioCategory GetCategory(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			ushort num = FAudio.FACTAudioEngine_GetCategory(this.handle, name);
			if (num == 65535)
			{
				throw new InvalidOperationException("Invalid category name!");
			}
			return new AudioCategory(this, num, name);
		}

		// Token: 0x060017EF RID: 6127 RVA: 0x0003D4E4 File Offset: 0x0003B6E4
		public float GetGlobalVariable(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			ushort num = FAudio.FACTAudioEngine_GetGlobalVariableIndex(this.handle, name);
			if (num == 65535)
			{
				throw new InvalidOperationException("Invalid variable name!");
			}
			float result;
			FAudio.FACTAudioEngine_GetGlobalVariable(this.handle, num, out result);
			return result;
		}

		// Token: 0x060017F0 RID: 6128 RVA: 0x0003D534 File Offset: 0x0003B734
		public void SetGlobalVariable(string name, float value)
		{
			if (string.IsNullOrEmpty(name))
			{
				throw new ArgumentNullException("name");
			}
			ushort num = FAudio.FACTAudioEngine_GetGlobalVariableIndex(this.handle, name);
			if (num == 65535)
			{
				throw new InvalidOperationException("Invalid variable name!");
			}
			FAudio.FACTAudioEngine_SetGlobalVariable(this.handle, num, value);
		}

		// Token: 0x060017F1 RID: 6129 RVA: 0x0003D582 File Offset: 0x0003B782
		public void Update()
		{
			FAudio.FACTAudioEngine_DoWork(this.handle);
		}

		// Token: 0x060017F2 RID: 6130 RVA: 0x0003D590 File Offset: 0x0003B790
		protected virtual void Dispose(bool disposing)
		{
			object obj = this.gcSync;
			lock (obj)
			{
				if (!this.IsDisposed)
				{
					if (this.Disposing != null)
					{
						this.Disposing(this, null);
					}
					FAudio.FACTAudioEngine_ShutDown(this.handle);
					FAudio.FACTAudioEngine_Release(this.handle);
					this.rendererDetails = null;
					this.IsDisposed = true;
				}
			}
		}

		// Token: 0x060017F3 RID: 6131 RVA: 0x0003D610 File Offset: 0x0003B810
		internal void RegisterPointer(IntPtr ptr, WeakReference reference)
		{
			Dictionary<IntPtr, WeakReference> obj = AudioEngine.xactPtrs;
			lock (obj)
			{
				AudioEngine.xactPtrs[ptr] = reference;
			}
		}

		// Token: 0x060017F4 RID: 6132 RVA: 0x0003D658 File Offset: 0x0003B858
		[MonoPInvokeCallback(typeof(FAudio.FACTNotificationCallback))]
		private unsafe static void OnXACTNotification(IntPtr notification)
		{
			FAudio.FACTNotification* ptr = (FAudio.FACTNotification*)((void*)notification);
			if (ptr->type == 7)
			{
				IntPtr pWaveBank = ptr->anon.waveBank.pWaveBank;
				Dictionary<IntPtr, WeakReference> obj = AudioEngine.xactPtrs;
				lock (obj)
				{
					WeakReference weakReference;
					if (AudioEngine.xactPtrs.TryGetValue(pWaveBank, out weakReference) && weakReference.IsAlive)
					{
						(weakReference.Target as WaveBank).OnWaveBankDestroyed();
					}
					AudioEngine.xactPtrs.Remove(pWaveBank);
					return;
				}
			}
			if (ptr->type == 6)
			{
				IntPtr pSoundBank = ptr->anon.soundBank.pSoundBank;
				Dictionary<IntPtr, WeakReference> obj = AudioEngine.xactPtrs;
				lock (obj)
				{
					WeakReference weakReference;
					if (AudioEngine.xactPtrs.TryGetValue(pSoundBank, out weakReference) && weakReference.IsAlive)
					{
						(weakReference.Target as SoundBank).OnSoundBankDestroyed();
					}
					AudioEngine.xactPtrs.Remove(pSoundBank);
					return;
				}
			}
			if (ptr->type == 4)
			{
				IntPtr pCue = ptr->anon.cue.pCue;
				Dictionary<IntPtr, WeakReference> obj = AudioEngine.xactPtrs;
				lock (obj)
				{
					WeakReference weakReference;
					if (AudioEngine.xactPtrs.TryGetValue(pCue, out weakReference) && weakReference.IsAlive)
					{
						(weakReference.Target as Cue).OnCueDestroyed();
					}
					AudioEngine.xactPtrs.Remove(pCue);
				}
			}
		}

		// Token: 0x060017F5 RID: 6133 RVA: 0x0003D7E0 File Offset: 0x0003B9E0
		internal static void ProgramExit(object sender, EventArgs e)
		{
			AudioEngine.ProgramExiting = true;
		}

		// Token: 0x04000AF1 RID: 2801
		public const int ContentVersion = 46;

		// Token: 0x04000AF3 RID: 2803
		internal readonly IntPtr handle;

		// Token: 0x04000AF4 RID: 2804
		internal readonly byte[] handle3D;

		// Token: 0x04000AF5 RID: 2805
		internal readonly ushort channels;

		// Token: 0x04000AF6 RID: 2806
		internal readonly object gcSync = new object();

		// Token: 0x04000AF7 RID: 2807
		private RendererDetail[] rendererDetails;

		// Token: 0x04000AF8 RID: 2808
		private readonly FAudio.FACTNotificationCallback xactNotificationFunc;

		// Token: 0x04000AF9 RID: 2809
		private FAudio.FACTNotificationDescription notificationDesc;

		// Token: 0x04000AFA RID: 2810
		private static readonly AudioEngine.IntPtrComparer comparer = new AudioEngine.IntPtrComparer();

		// Token: 0x04000AFB RID: 2811
		private static readonly Dictionary<IntPtr, WeakReference> xactPtrs = new Dictionary<IntPtr, WeakReference>(AudioEngine.comparer);

		// Token: 0x04000AFC RID: 2812
		internal static bool ProgramExiting = false;

		// Token: 0x020003E6 RID: 998
		private class IntPtrComparer : IEqualityComparer<IntPtr>
		{
			// Token: 0x06001B1E RID: 6942 RVA: 0x00040A0E File Offset: 0x0003EC0E
			public bool Equals(IntPtr x, IntPtr y)
			{
				return x == y;
			}

			// Token: 0x06001B1F RID: 6943 RVA: 0x00040A17 File Offset: 0x0003EC17
			public int GetHashCode(IntPtr obj)
			{
				return obj.GetHashCode();
			}
		}
	}
}
