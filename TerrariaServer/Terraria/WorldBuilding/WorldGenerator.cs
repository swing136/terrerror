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
	// Token: 0x02000184 RID: 388
	public class WorldGenerator
	{
		// Token: 0x17000225 RID: 549
		// (get) Token: 0x060019A4 RID: 6564 RVA: 0x004F5EF4 File Offset: 0x004F40F4
		public static List<GenPassResult> PassResults
		{
			get
			{
				return WorldGen.Manifest.GenPassResults;
			}
		}

		// Token: 0x060019A5 RID: 6565 RVA: 0x004F5F00 File Offset: 0x004F4100
		public WorldGenerator(int seed, WorldGenConfiguration configuration, GenerationProgress progress = null, WorldGenerator.Controller controller = null)
		{
			this._seed = seed;
			this._configuration = configuration;
			this._progress = ((progress == null) ? new GenerationProgress() : progress);
			this._controller = ((controller == null) ? new WorldGenerator.Controller(null) : controller);
		}

		// Token: 0x060019A6 RID: 6566 RVA: 0x004F5F5C File Offset: 0x004F415C
		public void Append(GenPass pass)
		{
			this._passes.Add(pass);
		}

		// Token: 0x060019A7 RID: 6567 RVA: 0x004F5F6C File Offset: 0x004F416C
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

		// Token: 0x060019A8 RID: 6568 RVA: 0x004F61AC File Offset: 0x004F43AC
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

		// Token: 0x060019A9 RID: 6569 RVA: 0x004F61F0 File Offset: 0x004F43F0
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

		// Token: 0x060019AA RID: 6570 RVA: 0x004F62F0 File Offset: 0x004F44F0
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

		// Token: 0x040015D7 RID: 5591
		internal readonly List<GenPass> _passes = new List<GenPass>();

		// Token: 0x040015D8 RID: 5592
		private readonly int _seed;

		// Token: 0x040015D9 RID: 5593
		private readonly WorldGenConfiguration _configuration;

		// Token: 0x040015DA RID: 5594
		private readonly GenerationProgress _progress;

		// Token: 0x040015DB RID: 5595
		private readonly WorldGenerator.Controller _controller;

		// Token: 0x040015DC RID: 5596
		private readonly object _controlLock = new object();

		// Token: 0x040015DD RID: 5597
		private GenPass _currentPass;

		// Token: 0x040015DE RID: 5598
		public static GenerationProgress CurrentGenerationProgress;

		// Token: 0x040015DF RID: 5599
		public static WorldGenerator.Controller CurrentController;

		// Token: 0x040015E0 RID: 5600
		private static Stopwatch _hashTime = new Stopwatch();

		// Token: 0x02000185 RID: 389
		public enum SnapshotFrequency
		{
			// Token: 0x040015E2 RID: 5602
			None = -1,
			// Token: 0x040015E3 RID: 5603
			Manual,
			// Token: 0x040015E4 RID: 5604
			Automatic,
			// Token: 0x040015E5 RID: 5605
			Always
		}

		// Token: 0x02000186 RID: 390
		public class Controller
		{
			// Token: 0x17000226 RID: 550
			// (get) Token: 0x060019AC RID: 6572 RVA: 0x004F6381 File Offset: 0x004F4581
			public List<GenPass> Passes
			{
				get
				{
					return this._generator._passes;
				}
			}

			// Token: 0x17000227 RID: 551
			// (get) Token: 0x060019AD RID: 6573 RVA: 0x004F638E File Offset: 0x004F458E
			public GenPass CurrentPass
			{
				get
				{
					return this._generator._currentPass;
				}
			}

			// Token: 0x17000228 RID: 552
			// (get) Token: 0x060019AE RID: 6574 RVA: 0x004F639B File Offset: 0x004F459B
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

			// Token: 0x17000229 RID: 553
			// (get) Token: 0x060019AF RID: 6575 RVA: 0x004F63C2 File Offset: 0x004F45C2
			// (set) Token: 0x060019B0 RID: 6576 RVA: 0x004F63CA File Offset: 0x004F45CA
			public GenPass PauseAfterPass { get; set; }

			// Token: 0x1700022A RID: 554
			// (get) Token: 0x060019B1 RID: 6577 RVA: 0x004F63D3 File Offset: 0x004F45D3
			// (set) Token: 0x060019B2 RID: 6578 RVA: 0x004F63DB File Offset: 0x004F45DB
			public bool PauseOnHashMismatch { get; set; }

			// Token: 0x1700022B RID: 555
			// (get) Token: 0x060019B3 RID: 6579 RVA: 0x004F63E4 File Offset: 0x004F45E4
			// (set) Token: 0x060019B4 RID: 6580 RVA: 0x004F63EC File Offset: 0x004F45EC
			public bool PausedDueToHashMismatch { get; set; }

			// Token: 0x1700022C RID: 556
			// (get) Token: 0x060019B5 RID: 6581 RVA: 0x004F63F5 File Offset: 0x004F45F5
			// (set) Token: 0x060019B6 RID: 6582 RVA: 0x004F63FD File Offset: 0x004F45FD
			public WorldGenerator.SnapshotFrequency SnapshotFrequency { get; set; }

			// Token: 0x1700022D RID: 557
			// (get) Token: 0x060019B7 RID: 6583 RVA: 0x004F6406 File Offset: 0x004F4606
			// (set) Token: 0x060019B8 RID: 6584 RVA: 0x004F640E File Offset: 0x004F460E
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

			// Token: 0x1700022E RID: 558
			// (get) Token: 0x060019B9 RID: 6585 RVA: 0x004F6429 File Offset: 0x004F4629
			// (set) Token: 0x060019BA RID: 6586 RVA: 0x004F6431 File Offset: 0x004F4631
			public bool QueuedAbort { get; set; }

			// Token: 0x060019BB RID: 6587 RVA: 0x004F643C File Offset: 0x004F463C
			public WorldGenSnapshot GetSnapshot(GenPass pass)
			{
				WorldGenSnapshot result;
				if (!this._snapshots.TryGetValue(pass, out result))
				{
					return null;
				}
				return result;
			}

			// Token: 0x060019BC RID: 6588 RVA: 0x004F645C File Offset: 0x004F465C
			public Controller(WorldManifest prevManifest = null)
			{
				this._previousManifest = prevManifest;
				this.PauseOnHashMismatch = true;
				this.SnapshotFrequency = WorldGenerator.SnapshotFrequency.None;
			}

			// Token: 0x060019BD RID: 6589 RVA: 0x004F647C File Offset: 0x004F467C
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

			// Token: 0x060019BE RID: 6590 RVA: 0x004F6554 File Offset: 0x004F4754
			internal void OnPaused()
			{
				WorldGenerator.SetDebugWorldGenUIVisibility(true);
				this.ForceUpdateProgress();
				Thread.Sleep(10);
			}

			// Token: 0x060019BF RID: 6591 RVA: 0x004F656C File Offset: 0x004F476C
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

			// Token: 0x060019C0 RID: 6592 RVA: 0x004F6708 File Offset: 0x004F4908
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

			// Token: 0x060019C1 RID: 6593 RVA: 0x004F67DC File Offset: 0x004F49DC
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

			// Token: 0x060019C2 RID: 6594 RVA: 0x004F6815 File Offset: 0x004F4A15
			public void DeleteAllSnapshots()
			{
				this.TryOperateInControlLock(delegate
				{
					this._snapshots.Clear();
					WorldGenSnapshot.DeleteAllForCurrentWorld();
				});
			}

			// Token: 0x060019C3 RID: 6595 RVA: 0x004F682C File Offset: 0x004F4A2C
			private int MsSinceLastSnapshot()
			{
				int num = this.Passes.GetRange(0, WorldGenerator.PassResults.Count).FindLastIndex(new Predicate<GenPass>(this._snapshots.ContainsKey));
				return WorldGenerator.PassResults.Skip(num + 1).Sum((GenPassResult r) => r.DurationMs);
			}

			// Token: 0x060019C4 RID: 6596 RVA: 0x004F6898 File Offset: 0x004F4A98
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

			// Token: 0x060019C5 RID: 6597 RVA: 0x004F69A5 File Offset: 0x004F4BA5
			public bool TryOperateInControlLock(Action action)
			{
				return Utils.TryOperateInLock(this._generator._controlLock, action);
			}

			// Token: 0x060019C6 RID: 6598 RVA: 0x004F69B8 File Offset: 0x004F4BB8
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

			// Token: 0x060019C7 RID: 6599 RVA: 0x004F69CC File Offset: 0x004F4BCC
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

			// Token: 0x060019C8 RID: 6600 RVA: 0x004F69E0 File Offset: 0x004F4BE0
			private void UpdatePreviousManifest()
			{
				if (this._previousManifest == null || WorldGenerator.PassResults.Count > this._previousManifest.GenPassResults.Count)
				{
					this._previousManifest = WorldGen.Manifest;
				}
			}

			// Token: 0x060019C9 RID: 6601 RVA: 0x004F6A14 File Offset: 0x004F4C14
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

			// Token: 0x060019CA RID: 6602 RVA: 0x004F6A64 File Offset: 0x004F4C64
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

			// Token: 0x060019CB RID: 6603 RVA: 0x004F6B00 File Offset: 0x004F4D00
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

			// Token: 0x060019CC RID: 6604 RVA: 0x004F6B64 File Offset: 0x004F4D64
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

			// Token: 0x040015E6 RID: 5606
			private WorldManifest _previousManifest;

			// Token: 0x040015E7 RID: 5607
			private Dictionary<GenPass, WorldGenSnapshot> _snapshots;

			// Token: 0x040015E8 RID: 5608
			public Action<WorldGenerator.Controller> OnPassesLoaded;

			// Token: 0x040015E9 RID: 5609
			private WorldGenerator _generator;

			// Token: 0x040015EE RID: 5614
			private bool _paused;
		}
	}
}
