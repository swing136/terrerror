using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Terraria.Social;
using Terraria.Utilities;

namespace Terraria.IO
{
	// Token: 0x02000118 RID: 280
	public class PlayerFileData : FileData
	{
		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600191F RID: 6431 RVA: 0x004FF6F9 File Offset: 0x004FD8F9
		// (set) Token: 0x06001920 RID: 6432 RVA: 0x004FF701 File Offset: 0x004FD901
		public Player Player
		{
			get
			{
				return this._player;
			}
			set
			{
				this._player = value;
				if (value != null)
				{
					this.Name = this._player.name;
				}
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06001921 RID: 6433 RVA: 0x004FF71E File Offset: 0x004FD91E
		// (set) Token: 0x06001922 RID: 6434 RVA: 0x004FF726 File Offset: 0x004FD926
		public bool ServerSideCharacter { get; private set; }

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06001923 RID: 6435 RVA: 0x004FF72F File Offset: 0x004FD92F
		public DateTime LastPlayed
		{
			get
			{
				return DateTime.FromBinary(this.Player.lastTimePlayerWasSaved);
			}
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x004FF741 File Offset: 0x004FD941
		public PlayerFileData() : base("Player")
		{
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x004FF764 File Offset: 0x004FD964
		public PlayerFileData(string path, bool cloudSave) : base("Player", path, cloudSave)
		{
		}

		// Token: 0x06001926 RID: 6438 RVA: 0x004FF78C File Offset: 0x004FD98C
		public static PlayerFileData CreateAndSave(Player player)
		{
			PlayerFileData playerFileData = new PlayerFileData();
			playerFileData.Metadata = FileMetadata.FromCurrentSettings(FileType.Player);
			playerFileData.Player = player;
			playerFileData._isCloudSave = (SocialAPI.Cloud != null && SocialAPI.Cloud.EnabledByDefault);
			playerFileData._path = Main.GetPlayerPathFromName(player.name, playerFileData.IsCloudSave);
			(playerFileData.IsCloudSave ? Main.CloudFavoritesData : Main.LocalFavoriteData).ClearEntry(playerFileData);
			Player.SavePlayer(playerFileData, true, false);
			return playerFileData;
		}

		// Token: 0x06001927 RID: 6439 RVA: 0x004FF806 File Offset: 0x004FDA06
		public override void SetAsActive()
		{
			Main.ActivePlayerFileData = this;
			Main.player[Main.myPlayer] = this.Player;
		}

		// Token: 0x06001928 RID: 6440 RVA: 0x004FF81F File Offset: 0x004FDA1F
		public void MarkAsServerSide()
		{
			this.ServerSideCharacter = true;
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x004FF828 File Offset: 0x004FDA28
		public override void MoveToCloud()
		{
			if (base.IsCloudSave || SocialAPI.Cloud == null)
			{
				return;
			}
			string playerPathFromName = Main.GetPlayerPathFromName(this.Name, true);
			if (FileUtilities.MoveToCloud(base.Path, playerPathFromName))
			{
				string fileName = base.GetFileName(false);
				string path = Main.PlayerPath + System.IO.Path.DirectorySeparatorChar.ToString() + fileName + System.IO.Path.DirectorySeparatorChar.ToString();
				string str = playerPathFromName.Substring(0, playerPathFromName.Length - 4);
				if (Directory.Exists(path))
				{
					string[] files = Directory.GetFiles(path);
					for (int i = 0; i < files.Length; i++)
					{
						string cloudPath = str + "/" + FileUtilities.GetFileName(files[i], true);
						FileUtilities.MoveToCloud(files[i], cloudPath);
					}
				}
				Main.LocalFavoriteData.ClearEntry(this);
				this._isCloudSave = true;
				this._path = playerPathFromName;
				Main.CloudFavoritesData.SaveFavorite(this);
			}
		}

		// Token: 0x0600192A RID: 6442 RVA: 0x004FF910 File Offset: 0x004FDB10
		public override void MoveToLocal()
		{
			if (!base.IsCloudSave || SocialAPI.Cloud == null)
			{
				return;
			}
			string playerPathFromName = Main.GetPlayerPathFromName(this.Name, false);
			if (FileUtilities.MoveToLocal(base.Path, playerPathFromName))
			{
				string fileName = base.GetFileName(false);
				string fileName2 = FileUtilities.GetFileName(playerPathFromName, false);
				string mapPath = System.IO.Path.Combine(Main.CloudPlayerPath, fileName);
				foreach (string text in (from path in SocialAPI.Cloud.GetFiles().ToList<string>()
				where this.MapBelongsToPath(mapPath, path)
				select path).ToList<string>())
				{
					string localPath = System.IO.Path.Combine(Main.PlayerPath, fileName2, FileUtilities.GetFileName(text, true));
					FileUtilities.MoveToLocal(text, localPath);
				}
				Main.CloudFavoritesData.ClearEntry(this);
				this._isCloudSave = false;
				this._path = playerPathFromName;
				Main.LocalFavoriteData.SaveFavorite(this);
			}
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x004FFA1C File Offset: 0x004FDC1C
		private bool MapBelongsToPath(string mapPath, string filePath)
		{
			if (!filePath.EndsWith(".map", StringComparison.CurrentCultureIgnoreCase))
			{
				return false;
			}
			string text = mapPath.Replace('\\', '/');
			if (!text.EndsWith("/"))
			{
				text += "/";
			}
			return filePath.StartsWith(text, StringComparison.CurrentCultureIgnoreCase);
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x004FFA65 File Offset: 0x004FDC65
		public void UpdatePlayTimer()
		{
			if (FocusHelper.AllowCountingPlayerTime)
			{
				this.StartPlayTimer();
				return;
			}
			this.PausePlayTimer();
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x004FFA7B File Offset: 0x004FDC7B
		public void StartPlayTimer()
		{
			if (this._isTimerActive)
			{
				return;
			}
			this._isTimerActive = true;
			if (!this._timer.IsRunning)
			{
				this._timer.Start();
			}
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x004FFAA5 File Offset: 0x004FDCA5
		public void PausePlayTimer()
		{
			this.StopPlayTimer();
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x004FFAAD File Offset: 0x004FDCAD
		public TimeSpan GetPlayTime()
		{
			if (this._timer.IsRunning)
			{
				return this._playTime + this._timer.Elapsed;
			}
			return this._playTime;
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x004FFADC File Offset: 0x004FDCDC
		public void UpdatePlayTimerAndKeepState()
		{
			bool isRunning = this._timer.IsRunning;
			this._playTime += this._timer.Elapsed;
			this._timer.Reset();
			if (isRunning)
			{
				this._timer.Start();
			}
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x004FFB28 File Offset: 0x004FDD28
		public void StopPlayTimer()
		{
			if (!this._isTimerActive)
			{
				return;
			}
			this._isTimerActive = false;
			if (this._timer.IsRunning)
			{
				this._playTime += this._timer.Elapsed;
				this._timer.Reset();
			}
		}

		// Token: 0x06001932 RID: 6450 RVA: 0x004FFB79 File Offset: 0x004FDD79
		public void SetPlayTime(TimeSpan time)
		{
			this._playTime = time;
		}

		// Token: 0x06001933 RID: 6451 RVA: 0x004FFB82 File Offset: 0x004FDD82
		public void Rename(string newName)
		{
			if (this.Player != null)
			{
				this.Player.name = newName.Trim();
			}
			Player.SavePlayer(this, false, false);
		}

		// Token: 0x0400152A RID: 5418
		private Player _player;

		// Token: 0x0400152B RID: 5419
		private TimeSpan _playTime = TimeSpan.Zero;

		// Token: 0x0400152C RID: 5420
		private readonly Stopwatch _timer = new Stopwatch();

		// Token: 0x0400152D RID: 5421
		private bool _isTimerActive;
	}
}
