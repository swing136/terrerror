using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Input.Touch;
using Microsoft.Xna.Framework.Media;

namespace Microsoft.Xna.Framework
{
	// Token: 0x0200001C RID: 28
	public static class FrameworkDispatcher
	{
		// Token: 0x06000B61 RID: 2913 RVA: 0x0001200C File Offset: 0x0001020C
		public static void Update()
		{
			List<DynamicSoundEffectInstance> streams = FrameworkDispatcher.Streams;
			lock (streams)
			{
				for (int i = 0; i < FrameworkDispatcher.Streams.Count; i++)
				{
					DynamicSoundEffectInstance dynamicSoundEffectInstance = FrameworkDispatcher.Streams[i];
					dynamicSoundEffectInstance.Update();
					if (dynamicSoundEffectInstance.IsDisposed)
					{
						i--;
					}
				}
			}
			if (Microphone.micList != null)
			{
				for (int j = 0; j < Microphone.micList.Count; j++)
				{
					Microphone.micList[j].CheckBuffer();
				}
			}
			MediaPlayer.Update();
			if (FrameworkDispatcher.ActiveSongChanged)
			{
				MediaPlayer.OnActiveSongChanged();
				FrameworkDispatcher.ActiveSongChanged = false;
			}
			if (FrameworkDispatcher.MediaStateChanged)
			{
				MediaPlayer.OnMediaStateChanged();
				FrameworkDispatcher.MediaStateChanged = false;
			}
			if (TouchPanel.TouchDeviceExists)
			{
				TouchPanel.Update();
			}
		}

		// Token: 0x04000532 RID: 1330
		internal static bool ActiveSongChanged = false;

		// Token: 0x04000533 RID: 1331
		internal static bool MediaStateChanged = false;

		// Token: 0x04000534 RID: 1332
		internal static List<DynamicSoundEffectInstance> Streams = new List<DynamicSoundEffectInstance>();
	}
}
