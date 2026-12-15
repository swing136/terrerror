using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Terraria.Social;
using Terraria.Utilities;

namespace Terraria.IO
{
	// Token: 0x02000340 RID: 832
	public class PlayerFileData : FileData
	{
		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060025DF RID: 9695 RVA: 0x00537E91 File Offset: 0x00536091
		// (set) Token: 0x060025E0 RID: 9696 RVA: 0x00537E99 File Offset: 0x00536099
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

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060025E1 RID: 9697 RVA: 0x00537EB6 File Offset: 0x005360B6
		// (set) Token: 0x060025E2 RID: 9698 RVA: 0x00537EBE File Offset: 0x005360BE
		public bool ServerSideCharacter { get; private set; }

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060025E3 RID: 9699 RVA: 0x00537EC7 File Offset: 0x005360C7
		public DateTime LastPlayed
		{
			get
			{
				return DateTime.FromBinary(this.Player.lastTimePlayerWasSaved);
			}
		}

		// Token: 0x060025E4 RID: 9700 RVA: 0x00537ED9 File Offset: 0x005360D9
		public PlayerFileData() : base("Player")
		{
		}

		// Token: 0x060025E5 RID: 9701 RVA: 0x00537EFC File Offset: 0x005360FC
		public PlayerFileData(string path, bool cloudSave) : base("Player", path, cloudSave)
		{
		}

		// Token: 0x060025E6 RID: 9702 RVA: 0x00537F24 File Offset: 0x00536124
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

		// Token: 0x060025E7 RID: 9703 RVA: 0x00537F9E File Offset: 0x0053619E
		public override void SetAsActive()
		{
			Main.ActivePlayerFileData = this;
			Main.player[Main.myPlayer] = this.Player;
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x00537FB7 File Offset: 0x005361B7
		public void MarkAsServerSide()
		{
			this.ServerSideCharacter = true;
		}

		// Token: 0x060025E9 RID: 9705 RVA: 0x00537FC0 File Offset: 0x005361C0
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

		// Token: 0x060025EA RID: 9706 RVA: 0x005380A8 File Offset: 0x005362A8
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

		// Token: 0x060025EB RID: 9707 RVA: 0x005381B4 File Offset: 0x005363B4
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

		// Token: 0x060025EC RID: 9708 RVA: 0x005381FD File Offset: 0x005363FD
		public void UpdatePlayTimer()
		{
			if (FocusHelper.AllowCountingPlayerTime)
			{
				this.StartPlayTimer();
				return;
			}
			this.PausePlayTimer();
		}

		// Token: 0x060025ED RID: 9709 RVA: 0x00538213 File Offset: 0x00536413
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

		// Token: 0x060025EE RID: 9710 RVA: 0x0053823D File Offset: 0x0053643D
		public void PausePlayTimer()
		{
			this.StopPlayTimer();
		}

		// Token: 0x060025EF RID: 9711 RVA: 0x00538245 File Offset: 0x00536445
		public TimeSpan GetPlayTime()
		{
			if (this._timer.IsRunning)
			{
				return this._playTime + this._timer.Elapsed;
			}
			return this._playTime;
		}

		// Token: 0x060025F0 RID: 9712 RVA: 0x00538274 File Offset: 0x00536474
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

		// Token: 0x060025F1 RID: 9713 RVA: 0x005382C0 File Offset: 0x005364C0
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

		// Token: 0x060025F2 RID: 9714 RVA: 0x00538311 File Offset: 0x00536511
		public void SetPlayTime(TimeSpan time)
		{
			this._playTime = time;
		}

		// Token: 0x060025F3 RID: 9715 RVA: 0x0053831A File Offset: 0x0053651A
		public void Rename(string newName)
		{
			if (this.Player != null)
			{
				this.Player.name = newName.Trim();
			}
			Player.SavePlayer(this, false, false);
		}

		// Token: 0x04001E3E RID: 7742
		private Player _player;

		// Token: 0x04001E3F RID: 7743
		private TimeSpan _playTime = TimeSpan.Zero;

		// Token: 0x04001E40 RID: 7744
		private readonly Stopwatch _timer = new Stopwatch();

		// Token: 0x04001E41 RID: 7745
		private bool _isTimerActive;
	}
}
