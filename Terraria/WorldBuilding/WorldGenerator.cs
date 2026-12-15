using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using ReLogic.Threading;
using Terraria.GameContent.UI.States;
using Terraria.Testing;
using Terraria.Utilities;

namespace Terraria.WorldBuilding
{
	// Token: 0x020001E4 RID: 484
	public class WorldGenerator
	{
		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06001DF4 RID: 7668 RVA: 0x0052A5CA File Offset: 0x005287CA
		public static List<GenPassResult> PassResults
		{
			get
			{
				return WorldGen.Manifest.GenPassResults;
			}
		}

		// Token: 0x06001DF5 RID: 7669 RVA: 0x0052A5D8 File Offset: 0x005287D8
		public WorldGenerator(int seed, WorldGenConfiguration configuration, GenerationProgress progress = null, WorldGenerator.Controller controller = null)
		{
			this._seed = seed;
			this._configuration = configuration;
			this._progress = ((progress == null) ? new GenerationProgress() : progress);
			this._controller = ((controller == null) ? new WorldGenerator.Controller(null) : controller);
		}

		// Token: 0x06001DF6 RID: 7670 RVA: 0x0052A634 File Offset: 0x00528834
		public void Append(GenPass pass)
		{
			this._passes.Add(pass);
		}

		// Token: 0x06001DF7 RID: 7671 RVA: 0x0052A644 File Offset: 0x00528844
		public bool GenerateWorld()
		{
			WorldGenerator._hashTime.Reset();
			this._controller.SetGenerator(this);
			WorldGenerator.CurrentController = this._controller;
			this._progress.TotalWeight = (from p in this._passes
			where p.Enabled
			select p).Sum((GenPass p) => p.Weight);
			WorldGenerator.CurrentGenerationProgress = this._progress;
			if (this._controller.PauseAfterPass != null)
			{
				WorldGenerator.SetDebugWorldGenUIVisibility(true);
			}
			bool flag = false;
			while (!this._controller.QueuedAbort)
			{
				if (!this._controller.Paused)
				{
					object controlLock = this._controlLock;
					lock (controlLock)
					{
						if (WorldGenerator.PassResults.Count != this._passes.Count)
						{
							this._currentPass = this._passes[WorldGenerator.PassResults.Count];
							GenPass currentPass = this._currentPass;
							lock (currentPass)
							{
								WorldGenerator.PassResults.Add(this.RunPass(this._currentPass));
								this._controller.OnPassCompleted();
							}
							this._currentPass = null;
							continue;
						}
					}
					IL_163:
					string str = string.Join<GenPassResult>("\n", WorldGenerator.PassResults);
					string format = "\nFinished world - Seed: {0} Width: {1}, Height: {2}, Evil: {3}, Difficulty: {4}\nTotal Generation Time: {5}\n";
					object[] array = new object[6];
					array[0] = Main.ActiveWorldFileData.SeedText;
					array[1] = Main.maxTilesX;
					array[2] = Main.maxTilesY;
					array[3] = WorldGen.WorldGenParam_Evil;
					array[4] = Main.GameMode;
					array[5] = WorldGenerator.PassResults.Sum((GenPassResult r) => r.DurationMs);
					Trace.WriteLine(str + string.Format(format, array));
					WorldGenerator.SetDebugWorldGenUIVisibility(false);
					WorldGenerator.CurrentGenerationProgress = null;
					WorldGenerator.CurrentController = null;
					return !flag;
				}
				this._controller.OnPaused();
			}
			flag = true;
			goto IL_163;
		}

		// Token: 0x06001DF8 RID: 7672 RVA: 0x0052A884 File Offset: 0x00528A84
		private static void SetDebugWorldGenUIVisibility(bool visible)
		{
			bool flag = UIWorldGenDebug.ActiveInstance != null;
			if (visible == flag)
			{
				return;
			}
			Main.RunOnMainThread(delegate()
			{
				if (visible)
				{
					UIWorldGenDebug.Open();
					return;
				}
				UIWorldGenDebug.Close();
			}).Wait();
		}

		// Token: 0x06001DF9 RID: 7673 RVA: 0x0052A8C8 File Offset: 0x00528AC8
		private GenPassResult RunPass(GenPass pass)
		{
			if (!pass.Enabled)
			{
				return new GenPassResult
				{
					Name = pass.Name,
					Skipped = true
				};
			}
			Stopwatch stopwatch = Stopwatch.StartNew();
			Main.rand = new UnifiedRandom(this._seed);
			this._progress.Start(pass.Weight);
			try
			{
				pass.Apply(this._progress, this._configuration.GetPassConfiguration(pass.Name));
			}
			catch (Exception ex)
			{
				this._controller.ReportException("Exception in Pass: " + pass.Name, ex, true);
			}
			this._progress.End();
			Invariant.Assert<string>(Liquid.numLiquid == 0 && LiquidBuffer.numLiquidBuffer == 0, "Liquid left in flux by pass: {0}", pass.Name);
			return new GenPassResult
			{
				Name = pass.Name,
				DurationMs = (int)stopwatch.ElapsedMilliseconds,
				RandNext = WorldGen.genRand.Next()
			};
		}

		// Token: 0x06001DFA RID: 7674 RVA: 0x0052A9C8 File Offset: 0x00528BC8
		public static uint HashWorld()
		{
			WorldGenerator._hashTime.Start();
			uint[] line_hashes = new uint[Main.maxTilesX];
			FastParallel.For(0, Main.maxTilesX, delegate(int x0, int x1, object _)
			{
				Tile[,] tile = Main.tile;
				int maxTilesY = Main.maxTilesY;
				for (int j = x0; j < x1; j++)
				{
					uint num3 = 0U;
					for (int k = 0; k < maxTilesY; k++)
					{
						num3 ^= (uint)TileSnapshot.TileStruct.From(tile[j, k]).GetHashCode();
						num3 = (num3 << 13 | num3 >> 19);
						num3 = num3 * 5U + 3864292196U;
					}
					line_hashes[j] = num3;
				}
			}, null);
			uint num = 0U;
			foreach (uint num2 in line_hashes)
			{
				num ^= num2;
				num = (num << 13 | num >> 19);
				num = num * 5U + 3864292196U;
			}
			WorldGenerator._hashTime.Stop();
			return num;
		}

		// Token: 0x040018B5 RID: 6325
		internal readonly List<GenPass> _passes = new List<GenPass>();

		// Token: 0x040018B6 RID: 6326
		private readonly int _seed;

		// Token: 0x040018B7 RID: 6327
		private readonly WorldGenConfiguration _configuration;

		// Token: 0x040018B8 RID: 6328
		private readonly GenerationProgress _progress;

		// Token: 0x040018B9 RID: 6329
		private readonly WorldGenerator.Controller _controller;

		// Token: 0x040018BA RID: 6330
		private readonly object _controlLock = new object();

		// Token: 0x040018BB RID: 6331
		private GenPass _currentPass;

		// Token: 0x040018BC RID: 6332
		public static GenerationProgress CurrentGenerationProgress;

		// Token: 0x040018BD RID: 6333
		public static WorldGenerator.Controller CurrentController;

		// Token: 0x040018BE RID: 6334
		private static Stopwatch _hashTime = new Stopwatch();

		// Token: 0x020001E5 RID: 485
		public enum SnapshotFrequency
		{
			// Token: 0x040018C0 RID: 6336
			None = -1,
			// Token: 0x040018C1 RID: 6337
			Manual,
			// Token: 0x040018C2 RID: 6338
			Automatic,
			// Token: 0x040018C3 RID: 6339
			Always
		}

		// Token: 0x020001E6 RID: 486
		public class Controller
		{
			// Token: 0x170002E5 RID: 741
			// (get) Token: 0x06001DFC RID: 7676 RVA: 0x0052AA59 File Offset: 0x00528C59
			public List<GenPass> Passes
			{
				get
				{
					return this._generator._passes;
				}
			}

			// Token: 0x170002E6 RID: 742
			// (get) Token: 0x06001DFD RID: 7677 RVA: 0x0052AA66 File Offset: 0x00528C66
			public GenPass CurrentPass
			{
				get
				{
					return this._generator._currentPass;
				}
			}

			// Token: 0x170002E7 RID: 743
			// (get) Token: 0x06001DFE RID: 7678 RVA: 0x0052AA73 File Offset: 0x00528C73
			public GenPass LastCompletedPass
			{
				get
				{
					if (WorldGenerator.PassResults.Count != 0)
					{
						return this.Passes[WorldGenerator.PassResults.Count - 1];
					}
					return null;
				}
			}

			// Token: 0x170002E8 RID: 744
			// (get) Token: 0x06001DFF RID: 7679 RVA: 0x0052AA9A File Offset: 0x00528C9A
			// (set) Token: 0x06001E00 RID: 7680 RVA: 0x0052AAA2 File Offset: 0x00528CA2
			public GenPass PauseAfterPass { get; set; }

			// Token: 0x170002E9 RID: 745
			// (get) Token: 0x06001E01 RID: 7681 RVA: 0x0052AAAB File Offset: 0x00528CAB
			// (set) Token: 0x06001E02 RID: 7682 RVA: 0x0052AAB3 File Offset: 0x00528CB3
			public bool PauseOnHashMismatch { get; set; }

			// Token: 0x170002EA RID: 746
			// (get) Token: 0x06001E03 RID: 7683 RVA: 0x0052AABC File Offset: 0x00528CBC
			// (set) Token: 0x06001E04 RID: 7684 RVA: 0x0052AAC4 File Offset: 0x00528CC4
			public bool PausedDueToHashMismatch { get; set; }

			// Token: 0x170002EB RID: 747
			// (get) Token: 0x06001E05 RID: 7685 RVA: 0x0052AACD File Offset: 0x00528CCD
			// (set) Token: 0x06001E06 RID: 7686 RVA: 0x0052AAD5 File Offset: 0x00528CD5
			public WorldGenerator.SnapshotFrequency SnapshotFrequency { get; set; }

			// Token: 0x170002EC RID: 748
			// (get) Token: 0x06001E07 RID: 7687 RVA: 0x0052AADE File Offset: 0x00528CDE
			// (set) Token: 0x06001E08 RID: 7688 RVA: 0x0052AAE6 File Offset: 0x00528CE6
			public bool Paused
			{
				get
				{
					return this._paused;
				}
				set
				{
					this._paused = value;
					if (value)
					{
						this.PauseAfterPass = null;
						return;
					}
					this.PausedDueToHashMismatch = false;
				}
			}

			// Token: 0x170002ED RID: 749
			// (get) Token: 0x06001E09 RID: 7689 RVA: 0x0052AB01 File Offset: 0x00528D01
			// (set) Token: 0x06001E0A RID: 7690 RVA: 0x0052AB09 File Offset: 0x00528D09
			public bool QueuedAbort { get; set; }

			// Token: 0x06001E0B RID: 7691 RVA: 0x0052AB14 File Offset: 0x00528D14
			public WorldGenSnapshot GetSnapshot(GenPass pass)
			{
				WorldGenSnapshot result;
				if (!this._snapshots.TryGetValue(pass, out result))
				{
					return null;
				}
				return result;
			}

			// Token: 0x06001E0C RID: 7692 RVA: 0x0052AB34 File Offset: 0x00528D34
			public Controller(WorldManifest prevManifest = null)
			{
				this._previousManifest = prevManifest;
				this.PauseOnHashMismatch = true;
				this.SnapshotFrequency = WorldGenerator.SnapshotFrequency.None;
			}

			// Token: 0x06001E0D RID: 7693 RVA: 0x0052AB54 File Offset: 0x00528D54
			internal void SetGenerator(WorldGenerator generator)
			{
				this._generator = generator;
				this._snapshots = WorldGenSnapshot.LoadSnapshots(this._previousManifest, this.Passes);
				if (this._previousManifest != null)
				{
					using (IEnumerator<GenPassResult> enumerator = (from r in this._previousManifest.GenPassResults
					where r.Skipped
					select r).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							GenPassResult r = enumerator.Current;
							GenPass genPass = this.Passes.SingleOrDefault((GenPass p) => p.Name == r.Name);
							if (genPass != null)
							{
								genPass.Disable();
							}
						}
					}
				}
				if (this.OnPassesLoaded != null)
				{
					this.OnPassesLoaded(this);
				}
			}

			// Token: 0x06001E0E RID: 7694 RVA: 0x0052AC2C File Offset: 0x00528E2C
			internal void OnPaused()
			{
				WorldGenerator.SetDebugWorldGenUIVisibility(true);
				this.ForceUpdateProgress();
				Thread.Sleep(10);
			}

			// Token: 0x06001E0F RID: 7695 RVA: 0x0052AC44 File Offset: 0x00528E44
			internal void OnPassCompleted()
			{
				int num = WorldGenerator.PassResults.Count - 1;
				GenPassResult genPassResult = WorldGenerator.PassResults[num];
				WorldGenSnapshot snapshot = this.GetSnapshot(this.CurrentPass);
				GenPass genPass = this.Passes.Skip(WorldGenerator.PassResults.Count).FirstOrDefault<GenPass>();
				if (UIWorldGenDebug.ActiveInstance != null || genPass == null)
				{
					genPassResult.Hash = new uint?(WorldGenerator.HashWorld());
				}
				Trace.WriteLine(genPassResult);
				foreach (GenPass genPass2 in this.Passes.Skip(num))
				{
					WorldGenSnapshot snapshot2 = this.GetSnapshot(genPass2);
					if (snapshot2 != null && !snapshot2.GenPassResults[num].Matches(genPassResult))
					{
						this._snapshots.Remove(genPass2);
					}
				}
				bool flag = this.SnapshotFrequency == WorldGenerator.SnapshotFrequency.Always || (this.SnapshotFrequency == WorldGenerator.SnapshotFrequency.Automatic && (this.MsSinceLastSnapshot() > 500 || (genPass != null && genPass == this.PauseAfterPass)));
				if (genPassResult.Skipped)
				{
					flag = false;
				}
				if (this.QueuedAbort)
				{
					flag = false;
				}
				if (snapshot != null && snapshot.IsValidHistoryOf(WorldGen.Manifest))
				{
					flag = false;
					if (snapshot.Outdated)
					{
						snapshot.ResaveForCurrentVersion();
					}
				}
				if (flag)
				{
					this.TryCreateSnapshot();
				}
				this.CheckLatestPassResultAgainstManifest(num, genPassResult, snapshot);
				if (this.PauseAfterPass == this.CurrentPass)
				{
					this.Paused = true;
				}
				if (!Main.gameMenu)
				{
					Main.QueueMainThreadAction(new Action(Main.sectionManager.SetAllFramedSectionsAsNeedingRefresh));
				}
			}

			// Token: 0x06001E10 RID: 7696 RVA: 0x0052ADE0 File Offset: 0x00528FE0
			private void CheckLatestPassResultAgainstManifest(int currentPassIndex, GenPassResult result, WorldGenSnapshot prevSnapshot)
			{
				if (this._previousManifest == null)
				{
					return;
				}
				if (currentPassIndex >= this._previousManifest.GenPassResults.Count)
				{
					return;
				}
				if (this._previousManifest.GenPassResults[currentPassIndex].Matches(result))
				{
					return;
				}
				this._previousManifest = null;
				string text = string.Format("{0} output changed since last gen.", this.CurrentPass.Name);
				if (this.PauseOnHashMismatch && prevSnapshot != null)
				{
					try
					{
						prevSnapshot.Load();
						this.ReportException(text + " The previous output has been loaded as a snapshot (use /swap and /snapshotdiff to compare)", null, true);
						goto IL_9E;
					}
					catch (Exception ex)
					{
						this.ReportException(text + "An attempt was made to load a snapshot of the previous output, but an exception occurred", ex, true);
						goto IL_9E;
					}
				}
				this.ReportException(text, null, this.PauseOnHashMismatch);
				IL_9E:
				if (this.PauseOnHashMismatch)
				{
					this.Paused = true;
					this.PausedDueToHashMismatch = true;
				}
			}

			// Token: 0x06001E11 RID: 7697 RVA: 0x0052AEB4 File Offset: 0x005290B4
			public void DeleteSnapshot(GenPass pass)
			{
				Utils.TryOperateInLock(pass, delegate
				{
					WorldGenSnapshot snap;
					if (this._snapshots.TryGetValue(pass, out snap))
					{
						this._snapshots.Remove(pass);
						WorldGenSnapshot.Delete(snap);
					}
				});
			}

			// Token: 0x06001E12 RID: 7698 RVA: 0x0052AEED File Offset: 0x005290ED
			public void DeleteAllSnapshots()
			{
				this.TryOperateInControlLock(delegate
				{
					this._snapshots.Clear();
					WorldGenSnapshot.DeleteAllForCurrentWorld();
				});
			}

			// Token: 0x06001E13 RID: 7699 RVA: 0x0052AF04 File Offset: 0x00529104
			private int MsSinceLastSnapshot()
			{
				int num = this.Passes.GetRange(0, WorldGenerator.PassResults.Count).FindLastIndex(new Predicate<GenPass>(this._snapshots.ContainsKey));
				return WorldGenerator.PassResults.Skip(num + 1).Sum((GenPassResult r) => r.DurationMs);
			}

			// Token: 0x06001E14 RID: 7700 RVA: 0x0052AF70 File Offset: 0x00529170
			public void ForceUpdateProgress()
			{
				GenerationProgress progress = this._generator._progress;
				progress.Message = ((WorldGenerator.PassResults.Count == 0) ? "World Cleared" : ("Paused after " + this.Passes[WorldGenerator.PassResults.Count - 1].Name));
				progress.TotalWeight = (from p in this.Passes
				where p.Enabled
				select p).Sum((GenPass p) => p.Weight);
				progress.TotalWeightedProgress = (from p in this.Passes.Take(WorldGenerator.PassResults.Count)
				where p.Enabled
				select p).Sum((GenPass p) => p.Weight);
			}

			// Token: 0x06001E15 RID: 7701 RVA: 0x0052B07D File Offset: 0x0052927D
			public bool TryOperateInControlLock(Action action)
			{
				return Utils.TryOperateInLock(this._generator._controlLock, action);
			}

			// Token: 0x06001E16 RID: 7702 RVA: 0x0052B090 File Offset: 0x00529290
			public bool TryCreateSnapshot()
			{
				return this.TryOperateInControlLock(delegate
				{
					if (WorldGen.Manifest.FinalHash == null)
					{
						Main.NewText("Pass was not run with worldgen debugging enabled, please re-run", 240, 30, 30);
						return;
					}
					uint? finalHash = WorldGen.Manifest.FinalHash;
					uint num = WorldGenerator.HashWorld();
					if (!(finalHash.GetValueOrDefault() == num & finalHash != null))
					{
						Main.NewText("World has been modified since last gen pass completed. Please rerun or use /snapshot instead", 240, 30, 30);
						return;
					}
					try
					{
						this._snapshots[this.LastCompletedPass] = WorldGenSnapshot.Create();
					}
					catch (Exception ex)
					{
						this.ReportException("Exception occured while creating snapshot", ex, true);
					}
				});
			}

			// Token: 0x06001E17 RID: 7703 RVA: 0x0052B0A4 File Offset: 0x005292A4
			public bool TryReset()
			{
				return this.TryOperateInControlLock(delegate
				{
					this.UpdatePreviousManifest();
					WorldGen.RestoreTemporaryStateChanges();
					WorldGen.clearWorld();
					WorldGen.Reset();
					this.ForceUpdateProgress();
					this.Paused = true;
					Main.NewText("World Reset", byte.MaxValue, byte.MaxValue, 0);
				});
			}

			// Token: 0x06001E18 RID: 7704 RVA: 0x0052B0B8 File Offset: 0x005292B8
			private void UpdatePreviousManifest()
			{
				if (this._previousManifest == null || WorldGenerator.PassResults.Count > this._previousManifest.GenPassResults.Count)
				{
					this._previousManifest = WorldGen.Manifest;
				}
			}

			// Token: 0x06001E19 RID: 7705 RVA: 0x0052B0EC File Offset: 0x005292EC
			public bool TryResetToSnapshot(GenPass pass)
			{
				WorldGenSnapshot snap = this.GetSnapshot(pass);
				return snap != null && !snap.Outdated && this.TryOperateInControlLock(delegate
				{
					try
					{
						this.UpdatePreviousManifest();
						snap.Restore();
						this.ForceUpdateProgress();
					}
					catch (Exception ex)
					{
						this.ReportException("Exception occured while restoring snapshot", ex, true);
					}
				});
			}

			// Token: 0x06001E1A RID: 7706 RVA: 0x0052B13C File Offset: 0x0052933C
			public bool TryRunToEndOfPass(GenPass pass, bool useSnapshots = true, bool mustRunPass = true)
			{
				if (!pass.Enabled)
				{
					return false;
				}
				int passIndex = this.Passes.IndexOf(pass);
				Func<GenPass, bool> <>9__1;
				if (this.TryOperateInControlLock(delegate
				{
					IEnumerable<GenPass> source = this.Passes.Take(passIndex + (mustRunPass ? 0 : 1)).Reverse<GenPass>();
					Func<GenPass, bool> predicate;
					if ((predicate = <>9__1) == null)
					{
						predicate = (<>9__1 = ((GenPass p) => this.GetSnapshot(p) != null && !this.GetSnapshot(p).Outdated));
					}
					GenPass genPass = source.FirstOrDefault(predicate);
					bool flag = passIndex < WorldGenerator.PassResults.Count;
					if (useSnapshots && genPass != null && (flag || this.Passes.IndexOf(genPass) >= WorldGenerator.PassResults.Count))
					{
						this.TryResetToSnapshot(genPass);
					}
					else if (flag)
					{
						this.TryReset();
					}
					if (WorldGenerator.PassResults.Count == passIndex + 1)
					{
						Invariant.Assert(!mustRunPass, "mustRunPass, but pass already completed, TryReset above failed?");
						this.Paused = true;
						return;
					}
					this.PauseAfterPass = pass;
					this.Paused = false;
				}))
				{
					return true;
				}
				if (pass == this.CurrentPass || passIndex > WorldGenerator.PassResults.Count)
				{
					this.PauseAfterPass = pass;
					return true;
				}
				return false;
			}

			// Token: 0x06001E1B RID: 7707 RVA: 0x0052B1D8 File Offset: 0x005293D8
			public bool TryResetToPreviousPass(GenPass pass)
			{
				int count = this.Passes.IndexOf(pass);
				GenPass genPass = this.Passes.Take(count).Reverse<GenPass>().FirstOrDefault((GenPass p) => p.Enabled);
				if (genPass == null)
				{
					return this.TryReset();
				}
				return this.TryRunToEndOfPass(genPass, true, false);
			}

			// Token: 0x06001E1C RID: 7708 RVA: 0x0052B23C File Offset: 0x0052943C
			internal void ReportException(string message, Exception ex = null, bool pause = true)
			{
				Trace.WriteLine((ex != null) ? ex.ToString() : message);
				if (!DebugOptions.enableDebugCommands)
				{
					return;
				}
				if (pause)
				{
					this.Paused = true;
				}
				WorldGenerator.SetDebugWorldGenUIVisibility(true);
				UIWorldGenDebug.ActiveInstance.UnhideChat();
				Main.NewText(message, byte.MaxValue, 0, 0);
			}

			// Token: 0x040018C4 RID: 6340
			private WorldManifest _previousManifest;

			// Token: 0x040018C5 RID: 6341
			private Dictionary<GenPass, WorldGenSnapshot> _snapshots;

			// Token: 0x040018C6 RID: 6342
			public Action<WorldGenerator.Controller> OnPassesLoaded;

			// Token: 0x040018C7 RID: 6343
			private WorldGenerator _generator;

			// Token: 0x040018CC RID: 6348
			private bool _paused;
		}
	}
}
