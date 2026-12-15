using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Steamworks;
using Terraria.DataStructures;
using Terraria.GameContent.UI.States;
using Terraria.IO;
using Terraria.Social.Base;

namespace Terraria.Social.Steam
{
	// Token: 0x02000342 RID: 834
	public class WorkshopSocialModule : WorkshopSocialModule
	{
		// Token: 0x0600273E RID: 10046 RVA: 0x005595E0 File Offset: 0x005577E0
		public override void Initialize()
		{
			base.Branding = new WorkshopBranding
			{
				ResourcePackBrand = ResourcePack.BrandingType.SteamWorkshop
			};
			this._publisherInstances = new List<WorkshopHelper.UGCBased.APublisherInstance>();
			base.ProgressReporter = new WorkshopProgressReporter(this._publisherInstances);
			base.SupportedTags = new SupportedWorkshopTags();
			this._contentBaseFolder = Main.SavePath + Path.DirectorySeparatorChar.ToString() + "Workshop";
			this._downloader = WorkshopHelper.UGCBased.Downloader.Create();
			this._publishedItems = WorkshopHelper.UGCBased.PublishedItemsFinder.Create();
			WorkshopIssueReporter workshopIssueReporter = new WorkshopIssueReporter();
			workshopIssueReporter.OnNeedToOpenUI += this._issueReporter_OnNeedToOpenUI;
			workshopIssueReporter.OnNeedToNotifyUI += this._issueReporter_OnNeedToNotifyUI;
			base.IssueReporter = workshopIssueReporter;
			UIWorkshopHub.OnWorkshopHubMenuOpened += this.RefreshSubscriptionsAndPublishings;
		}

		// Token: 0x0600273F RID: 10047 RVA: 0x005596A0 File Offset: 0x005578A0
		private void _issueReporter_OnNeedToNotifyUI()
		{
			Main.IssueReporterIndicator.AttemptLettingPlayerKnow();
			Main.WorkshopPublishingIndicator.Hide();
		}

		// Token: 0x06002740 RID: 10048 RVA: 0x005596B6 File Offset: 0x005578B6
		private void _issueReporter_OnNeedToOpenUI()
		{
			Main.OpenReportsMenu();
		}

		// Token: 0x06002741 RID: 10049 RVA: 0x0000B7AA File Offset: 0x000099AA
		public override void Shutdown()
		{
		}

		// Token: 0x06002742 RID: 10050 RVA: 0x005596BD File Offset: 0x005578BD
		public override void LoadEarlyContent()
		{
			this.RefreshSubscriptionsAndPublishings();
		}

		// Token: 0x06002743 RID: 10051 RVA: 0x005596C5 File Offset: 0x005578C5
		private void RefreshSubscriptionsAndPublishings()
		{
			this._downloader.Refresh(base.IssueReporter);
			this._publishedItems.Refresh();
		}

		// Token: 0x06002744 RID: 10052 RVA: 0x005596E4 File Offset: 0x005578E4
		public override List<string> GetListOfSubscribedWorldPaths()
		{
			return (from folderPath in this._downloader.WorldPaths
			select folderPath + Path.DirectorySeparatorChar.ToString() + "world.wld").ToList<string>();
		}

		// Token: 0x06002745 RID: 10053 RVA: 0x0055971A File Offset: 0x0055791A
		public override List<string> GetListOfSubscribedResourcePackPaths()
		{
			return this._downloader.ResourcePackPaths;
		}

		// Token: 0x06002746 RID: 10054 RVA: 0x00559728 File Offset: 0x00557928
		public override bool TryGetPath(string pathEnd, out string fullPathFound)
		{
			fullPathFound = null;
			string text = this._downloader.ResourcePackPaths.FirstOrDefault((string x) => x.EndsWith(pathEnd));
			if (text == null)
			{
				return false;
			}
			fullPathFound = text;
			return true;
		}

		// Token: 0x06002747 RID: 10055 RVA: 0x0055976B File Offset: 0x0055796B
		private void Forget(WorkshopHelper.UGCBased.APublisherInstance instance)
		{
			this._publisherInstances.Remove(instance);
			this.RefreshSubscriptionsAndPublishings();
		}

		// Token: 0x06002748 RID: 10056 RVA: 0x00559780 File Offset: 0x00557980
		public override void PublishWorld(WorldFileData world, WorkshopItemPublishSettings settings)
		{
			string name = world.Name;
			string textForWorld = this.GetTextForWorld(world);
			string[] usedTagsInternalNames = settings.GetUsedTagsInternalNames();
			string text = this.GetTemporaryFolderPath() + world.GetFileName(false);
			if (!this.MakeTemporaryFolder(text))
			{
				return;
			}
			WorkshopHelper.UGCBased.WorldPublisherInstance worldPublisherInstance = new WorkshopHelper.UGCBased.WorldPublisherInstance(world);
			this._publisherInstances.Add(worldPublisherInstance);
			worldPublisherInstance.PublishContent(this._publishedItems, base.IssueReporter, new WorkshopHelper.UGCBased.APublisherInstance.FinishedPublishingAction(this.Forget), name, textForWorld, text, settings.PreviewImagePath, settings.Publicity, usedTagsInternalNames);
		}

		// Token: 0x06002749 RID: 10057 RVA: 0x00559804 File Offset: 0x00557A04
		private string GetTextForWorld(WorldFileData world)
		{
			string text = "This is \"";
			text += world.Name;
			int worldSizeX = world.WorldSizeX;
			string text2;
			if (worldSizeX != 4200)
			{
				if (worldSizeX != 6400)
				{
					if (worldSizeX != 8400)
					{
						text2 = "custom";
					}
					else
					{
						text2 = "large";
					}
				}
				else
				{
					text2 = "medium";
				}
			}
			else
			{
				text2 = "small";
			}
			string text3;
			switch (world.GameMode)
			{
			case 0:
				text3 = "classic";
				break;
			case 1:
				text3 = "expert";
				break;
			case 2:
				text3 = "master";
				break;
			case 3:
				text3 = "journey";
				break;
			default:
				text3 = "custom";
				break;
			}
			text = string.Concat(new string[]
			{
				text,
				"\", a ",
				text2.ToLower(),
				" ",
				text3.ToLower(),
				" world"
			});
			text = text + " infected by the " + (world.HasCorruption ? "corruption" : "crimson");
			if (world.IsHardMode)
			{
				text += ", in hardmode";
			}
			return text + ".";
		}

		// Token: 0x0600274A RID: 10058 RVA: 0x00559930 File Offset: 0x00557B30
		public override void PublishResourcePack(ResourcePack resourcePack, WorkshopItemPublishSettings settings)
		{
			if (resourcePack.IsCompressed)
			{
				base.IssueReporter.ReportInstantUploadProblem("Workshop.ReportIssue_CannotPublishZips");
				return;
			}
			string name = resourcePack.Name;
			string text = resourcePack.Description;
			if (string.IsNullOrWhiteSpace(text))
			{
				text = "";
			}
			string[] usedTagsInternalNames = settings.GetUsedTagsInternalNames();
			string fullPath = resourcePack.FullPath;
			WorkshopHelper.UGCBased.ResourcePackPublisherInstance resourcePackPublisherInstance = new WorkshopHelper.UGCBased.ResourcePackPublisherInstance(resourcePack);
			this._publisherInstances.Add(resourcePackPublisherInstance);
			resourcePackPublisherInstance.PublishContent(this._publishedItems, base.IssueReporter, new WorkshopHelper.UGCBased.APublisherInstance.FinishedPublishingAction(this.Forget), name, text, fullPath, settings.PreviewImagePath, settings.Publicity, usedTagsInternalNames);
		}

		// Token: 0x0600274B RID: 10059 RVA: 0x005599C4 File Offset: 0x00557BC4
		private string GetTemporaryFolderPath()
		{
			ulong steamID = SteamUser.GetSteamID().m_SteamID;
			return this._contentBaseFolder + Path.DirectorySeparatorChar.ToString() + steamID.ToString() + Path.DirectorySeparatorChar.ToString();
		}

		// Token: 0x0600274C RID: 10060 RVA: 0x00559A08 File Offset: 0x00557C08
		private bool MakeTemporaryFolder(string temporaryFolderPath)
		{
			bool result = true;
			if (!Utils.TryCreatingDirectory(temporaryFolderPath))
			{
				base.IssueReporter.ReportDelayedUploadProblem("Workshop.ReportIssue_CouldNotCreateTemporaryFolder");
				result = false;
			}
			return result;
		}

		// Token: 0x0600274D RID: 10061 RVA: 0x00559A32 File Offset: 0x00557C32
		public override void ImportDownloadedWorldToLocalSaves(WorldFileData world, string newDisplayName, Action onCompleted)
		{
			Main.menuMode = 10;
			world.CopyToLocal(newDisplayName, onCompleted);
		}

		// Token: 0x0600274E RID: 10062 RVA: 0x00559A44 File Offset: 0x00557C44
		public List<IssueReport> GetReports()
		{
			List<IssueReport> list = new List<IssueReport>();
			if (base.IssueReporter != null)
			{
				list.AddRange(base.IssueReporter.GetReports());
			}
			return list;
		}

		// Token: 0x0600274F RID: 10063 RVA: 0x00559A74 File Offset: 0x00557C74
		public override bool TryGetInfoForWorld(WorldFileData world, out FoundWorkshopEntryInfo info)
		{
			info = null;
			string text = this.GetTemporaryFolderPath() + world.GetFileName(false);
			return Directory.Exists(text) && AWorkshopEntry.TryReadingManifest(text + Path.DirectorySeparatorChar.ToString() + "workshop.json", out info);
		}

		// Token: 0x06002750 RID: 10064 RVA: 0x00559AC4 File Offset: 0x00557CC4
		public override bool TryGetInfoForResourcePack(ResourcePack resourcePack, out FoundWorkshopEntryInfo info)
		{
			info = null;
			string fullPath = resourcePack.FullPath;
			return Directory.Exists(fullPath) && AWorkshopEntry.TryReadingManifest(fullPath + Path.DirectorySeparatorChar.ToString() + "workshop.json", out info);
		}

		// Token: 0x04001F99 RID: 8089
		private WorkshopHelper.UGCBased.Downloader _downloader;

		// Token: 0x04001F9A RID: 8090
		private WorkshopHelper.UGCBased.PublishedItemsFinder _publishedItems;

		// Token: 0x04001F9B RID: 8091
		private List<WorkshopHelper.UGCBased.APublisherInstance> _publisherInstances;

		// Token: 0x04001F9C RID: 8092
		private string _contentBaseFolder;
	}
}
