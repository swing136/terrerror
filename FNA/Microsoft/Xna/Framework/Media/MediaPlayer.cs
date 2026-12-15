using System;
using System.Diagnostics;

namespace Microsoft.Xna.Framework.Media
{
	// Token: 0x02000046 RID: 70
	public static class MediaPlayer
	{
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000EC8 RID: 3784 RVA: 0x0001FD00 File Offset: 0x0001DF00
		public static bool GameHasControl
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000EC9 RID: 3785 RVA: 0x0001FD03 File Offset: 0x0001DF03
		// (set) Token: 0x06000ECA RID: 3786 RVA: 0x0001FD0A File Offset: 0x0001DF0A
		public static bool IsMuted
		{
			get
			{
				return MediaPlayer.INTERNAL_isMuted;
			}
			set
			{
				MediaPlayer.INTERNAL_isMuted = value;
				FAudio.XNA_SetSongVolume(MediaPlayer.INTERNAL_isMuted ? 0f : MediaPlayer.INTERNAL_volume);
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x0001FD2A File Offset: 0x0001DF2A
		// (set) Token: 0x06000ECC RID: 3788 RVA: 0x0001FD31 File Offset: 0x0001DF31
		public static bool IsRepeating { get; set; }

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000ECD RID: 3789 RVA: 0x0001FD39 File Offset: 0x0001DF39
		// (set) Token: 0x06000ECE RID: 3790 RVA: 0x0001FD40 File Offset: 0x0001DF40
		public static bool IsShuffled { get; set; }

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000ECF RID: 3791 RVA: 0x0001FD48 File Offset: 0x0001DF48
		public static TimeSpan PlayPosition
		{
			get
			{
				return MediaPlayer.timer.Elapsed;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000ED0 RID: 3792 RVA: 0x0001FD54 File Offset: 0x0001DF54
		// (set) Token: 0x06000ED1 RID: 3793 RVA: 0x0001FD5B File Offset: 0x0001DF5B
		public static MediaQueue Queue { get; private set; } = new MediaQueue();

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000ED2 RID: 3794 RVA: 0x0001FD63 File Offset: 0x0001DF63
		// (set) Token: 0x06000ED3 RID: 3795 RVA: 0x0001FD6A File Offset: 0x0001DF6A
		public static MediaState State
		{
			get
			{
				return MediaPlayer.INTERNAL_state;
			}
			private set
			{
				if (MediaPlayer.INTERNAL_state != value)
				{
					MediaPlayer.INTERNAL_state = value;
					FrameworkDispatcher.MediaStateChanged = true;
				}
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x0001FD80 File Offset: 0x0001DF80
		// (set) Token: 0x06000ED5 RID: 3797 RVA: 0x0001FD87 File Offset: 0x0001DF87
		public static float Volume
		{
			get
			{
				return MediaPlayer.INTERNAL_volume;
			}
			set
			{
				MediaPlayer.INTERNAL_volume = MathHelper.Clamp(value, 0f, 1f);
				FAudio.XNA_SetSongVolume(MediaPlayer.IsMuted ? 0f : MediaPlayer.INTERNAL_volume);
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x0001FDB6 File Offset: 0x0001DFB6
		// (set) Token: 0x06000ED7 RID: 3799 RVA: 0x0001FDC0 File Offset: 0x0001DFC0
		public static bool IsVisualizationEnabled
		{
			get
			{
				return FAudio.XNA_VisualizationEnabled() == 1U;
			}
			set
			{
				FAudio.XNA_EnableVisualization((value > false) ? 1U : 0U);
			}
		}

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x06000ED8 RID: 3800 RVA: 0x0001FDCC File Offset: 0x0001DFCC
		// (remove) Token: 0x06000ED9 RID: 3801 RVA: 0x0001FE00 File Offset: 0x0001E000
		public static event EventHandler<EventArgs> ActiveSongChanged;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x06000EDA RID: 3802 RVA: 0x0001FE34 File Offset: 0x0001E034
		// (remove) Token: 0x06000EDB RID: 3803 RVA: 0x0001FE68 File Offset: 0x0001E068
		public static event EventHandler<EventArgs> MediaStateChanged;

		// Token: 0x06000EDC RID: 3804 RVA: 0x0001FE9C File Offset: 0x0001E09C
		static MediaPlayer()
		{
			AppDomain.CurrentDomain.ProcessExit += MediaPlayer.ProgramExit;
		}

		// Token: 0x06000EDD RID: 3805 RVA: 0x0001FEFF File Offset: 0x0001E0FF
		public static void MoveNext()
		{
			MediaPlayer.NextSong(1);
		}

		// Token: 0x06000EDE RID: 3806 RVA: 0x0001FF07 File Offset: 0x0001E107
		public static void MovePrevious()
		{
			MediaPlayer.NextSong(-1);
		}

		// Token: 0x06000EDF RID: 3807 RVA: 0x0001FF0F File Offset: 0x0001E10F
		public static void Pause()
		{
			if (MediaPlayer.State != MediaState.Playing || MediaPlayer.Queue.ActiveSong == null)
			{
				return;
			}
			FAudio.XNA_PauseSong();
			MediaPlayer.timer.Stop();
			MediaPlayer.State = MediaState.Paused;
		}

		// Token: 0x06000EE0 RID: 3808 RVA: 0x0001FF44 File Offset: 0x0001E144
		public static void Play(Song song)
		{
			Song song2 = (MediaPlayer.Queue.Count > 0) ? MediaPlayer.Queue[0] : null;
			MediaPlayer.Queue.Clear();
			MediaPlayer.numSongsInQueuePlayed = 0;
			MediaPlayer.LoadSong(song);
			MediaPlayer.Queue.ActiveSongIndex = 0;
			MediaPlayer.PlaySong(song);
			if (song2 != song)
			{
				FrameworkDispatcher.ActiveSongChanged = true;
			}
		}

		// Token: 0x06000EE1 RID: 3809 RVA: 0x0001FFA1 File Offset: 0x0001E1A1
		public static void Play(SongCollection songs)
		{
			MediaPlayer.Play(songs, 0);
		}

		// Token: 0x06000EE2 RID: 3810 RVA: 0x0001FFAC File Offset: 0x0001E1AC
		public static void Play(SongCollection songs, int index)
		{
			MediaPlayer.Queue.Clear();
			MediaPlayer.numSongsInQueuePlayed = 0;
			foreach (Song song in songs)
			{
				MediaPlayer.LoadSong(song);
			}
			MediaPlayer.Queue.ActiveSongIndex = index;
			MediaPlayer.PlaySong(MediaPlayer.Queue.ActiveSong);
		}

		// Token: 0x06000EE3 RID: 3811 RVA: 0x0002001C File Offset: 0x0001E21C
		public static void Resume()
		{
			if (MediaPlayer.State != MediaState.Paused)
			{
				return;
			}
			FAudio.XNA_ResumeSong();
			MediaPlayer.timer.Start();
			MediaPlayer.State = MediaState.Playing;
		}

		// Token: 0x06000EE4 RID: 3812 RVA: 0x0002003C File Offset: 0x0001E23C
		public static void Stop()
		{
			if (MediaPlayer.State == MediaState.Stopped)
			{
				return;
			}
			FAudio.XNA_StopSong();
			MediaPlayer.timer.Stop();
			MediaPlayer.timer.Reset();
			for (int i = 0; i < MediaPlayer.Queue.Count; i++)
			{
				MediaPlayer.Queue[i].PlayCount = 0;
			}
			MediaPlayer.State = MediaState.Stopped;
		}

		// Token: 0x06000EE5 RID: 3813 RVA: 0x00020096 File Offset: 0x0001E296
		public static void GetVisualizationData(VisualizationData data)
		{
			FAudio.XNA_GetSongVisualizationData(data.freq, data.samp, 256U);
		}

		// Token: 0x06000EE6 RID: 3814 RVA: 0x000200B0 File Offset: 0x0001E2B0
		internal static void Update()
		{
			if (MediaPlayer.Queue == null || MediaPlayer.Queue.ActiveSong == null || MediaPlayer.State != MediaState.Playing || FAudio.XNA_GetSongEnded() == 0U)
			{
				return;
			}
			MediaPlayer.numSongsInQueuePlayed++;
			if (MediaPlayer.numSongsInQueuePlayed >= MediaPlayer.Queue.Count)
			{
				MediaPlayer.numSongsInQueuePlayed = 0;
				if (!MediaPlayer.IsRepeating)
				{
					MediaPlayer.Stop();
					FrameworkDispatcher.ActiveSongChanged = true;
					return;
				}
			}
			MediaPlayer.MoveNext();
		}

		// Token: 0x06000EE7 RID: 3815 RVA: 0x00020121 File Offset: 0x0001E321
		internal static void OnActiveSongChanged()
		{
			if (MediaPlayer.ActiveSongChanged != null)
			{
				MediaPlayer.ActiveSongChanged(null, EventArgs.Empty);
			}
		}

		// Token: 0x06000EE8 RID: 3816 RVA: 0x0002013A File Offset: 0x0001E33A
		internal static void OnMediaStateChanged()
		{
			if (MediaPlayer.MediaStateChanged != null)
			{
				MediaPlayer.MediaStateChanged(null, EventArgs.Empty);
			}
		}

		// Token: 0x06000EE9 RID: 3817 RVA: 0x00020153 File Offset: 0x0001E353
		private static void LoadSong(Song song)
		{
			MediaPlayer.Queue.Add(new Song(song.handle, song.Name));
		}

		// Token: 0x06000EEA RID: 3818 RVA: 0x00020170 File Offset: 0x0001E370
		private static void NextSong(int direction)
		{
			MediaPlayer.Stop();
			if (MediaPlayer.IsRepeating && MediaPlayer.Queue.ActiveSongIndex >= MediaPlayer.Queue.Count - 1)
			{
				MediaPlayer.Queue.ActiveSongIndex = 0;
				direction = 0;
			}
			if (MediaPlayer.IsShuffled)
			{
				MediaPlayer.Queue.ActiveSongIndex = MediaPlayer.random.Next(MediaPlayer.Queue.Count);
			}
			else
			{
				MediaPlayer.Queue.ActiveSongIndex = MathHelper.Clamp(MediaPlayer.Queue.ActiveSongIndex + direction, 0, MediaPlayer.Queue.Count - 1);
			}
			Song song = MediaPlayer.Queue[MediaPlayer.Queue.ActiveSongIndex];
			if (song != null)
			{
				MediaPlayer.PlaySong(song);
			}
			FrameworkDispatcher.ActiveSongChanged = true;
		}

		// Token: 0x06000EEB RID: 3819 RVA: 0x00020228 File Offset: 0x0001E428
		private static void PlaySong(Song song)
		{
			if (!MediaPlayer.initialized)
			{
				FAudio.XNA_SongInit();
				MediaPlayer.initialized = true;
			}
			song.Duration = TimeSpan.FromSeconds((double)FAudio.XNA_PlaySong(song.handle));
			MediaPlayer.timer.Start();
			MediaPlayer.State = MediaState.Playing;
		}

		// Token: 0x06000EEC RID: 3820 RVA: 0x00020263 File Offset: 0x0001E463
		private static void ProgramExit(object sender, EventArgs e)
		{
			if (MediaPlayer.initialized)
			{
				FAudio.XNA_SongQuit();
				MediaPlayer.initialized = false;
			}
		}

		// Token: 0x040005EC RID: 1516
		private static bool INTERNAL_isMuted = false;

		// Token: 0x040005ED RID: 1517
		private static MediaState INTERNAL_state = MediaState.Stopped;

		// Token: 0x040005EE RID: 1518
		private static float INTERNAL_volume = 1f;

		// Token: 0x040005EF RID: 1519
		private static bool initialized = false;

		// Token: 0x040005F0 RID: 1520
		private static int numSongsInQueuePlayed = 0;

		// Token: 0x040005F1 RID: 1521
		private static Stopwatch timer = new Stopwatch();

		// Token: 0x040005F2 RID: 1522
		private static readonly Random random = new Random();
	}
}
