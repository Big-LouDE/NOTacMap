using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Threading;
using Unity.Collections;
using UnityEngine;

namespace NOTacMap
{
	// The height of the ground over the whole map, for the Night and Low flying looks. The game has no ready height picture, so the
	// ground is measured with rays straight down, a small bundle per frame (about 1 ms a frame for 4 to 5 seconds). It only starts
	// when a map page asks for the heights, once per map, and the result is kept until the game closes.
	internal static class HeightMap
	{
		private const int LongSide = 1024;
		private const float StartHeight = 12000f, RayLength = 20000f;
		private const double BudgetMs = 1.0;
		private const float WaitSeconds = 3f;   // after a map has loaded
		private const short Nothing = short.MinValue;

		private static readonly Dictionary<string, byte[]> done = new Dictionary<string, byte[]>();   // locked: the web server reads it
		private static volatile bool wanted;
		private static volatile int percent;

		private static string map;      // being measured now, null when nothing is
		private static volatile string failed;    // gave up on this map
		private static volatile string packing;   // measured, the result is being packed
		private static string seen;
		private static float seenAt, sizeX, sizeY;
		private static int width, height, next, batch;
		private static short[] heights;
		private static float startedAt;

		// Web server thread: the packed heights of the current map, or null while they are not there yet. Asking starts the measuring.
		// Unpacked: width and height as int32, then one int16 per point in meters, rows from the south west, -32768 = no ground.
		// gaveUp: there will be none for this map.
		internal static byte[] Get(out int percentDone, out bool gaveUp)
		{
			percentDone = percent;
			gaveUp = false;
			string name = MapImageCapture.MapName;
			if (string.IsNullOrEmpty(name)) return null;
			lock (done)
			{
				if (done.TryGetValue(name, out byte[] packed)) return packed;
			}
			if (name == failed) { gaveUp = true; return null; }
			wanted = true;
			return null;
		}

		// Main thread, every frame.
		internal static void Update()
		{
			if (!wanted && map == null) return;
			if (!MapImageCapture.Current || Datum.origin == null) { Stop(); seen = null; return; }
			string name = MapImageCapture.MapName;
			if (name != seen) { Stop(); seen = name; seenAt = Time.unscaledTime; }
			if (map == null)
			{
				if (name == failed || name == packing || Time.unscaledTime - seenAt < WaitSeconds) return;
				lock (done)
				{
					if (done.ContainsKey(name)) { wanted = false; return; }
				}
				Begin(name);
				if (map == null) return;
			}
			try
			{
				Measure();
			}
			catch (Exception)
			{
				failed = name;
				Stop();
				throw;   // Plugin logs it once
			}
			percent = (int)(100L * next / heights.Length);
			if (next == heights.Length) Finish();
		}

		private static void Begin(string name)
		{
			sizeX = MapImageCapture.MapSizeX;
			sizeY = MapImageCapture.MapSizeY;
			float longer = Mathf.Max(sizeX, sizeY);
			if (longer <= 0f) { failed = name; return; }
			width = Mathf.Max(1, Mathf.RoundToInt(LongSide * sizeX / longer));
			height = Mathf.Max(1, Mathf.RoundToInt(LongSide * sizeY / longer));
			heights = new short[width * height];
			next = 0;
			batch = 256;
			percent = 0;
			startedAt = Time.unscaledTime;
			map = name;
		}

		private static void Stop()
		{
			map = null;
			heights = null;
			percent = 0;
		}

		// Started and finished in the same frame, so a shift of the game's origin can not get in between.
		private static void Measure()
		{
			var watch = System.Diagnostics.Stopwatch.StartNew();
			int count = Mathf.Min(batch, heights.Length - next);
			var rays = new NativeArray<RaycastCommand>(count, Allocator.TempJob);
			var results = new NativeArray<RaycastHit>(count, Allocator.TempJob);
			try
			{
				var query = new QueryParameters(PhysicsLayers.StaticsMask, false, QueryTriggerInteraction.Ignore, false);
				for (int i = 0; i < count; i++)
				{
					rays[i] = new RaycastCommand(PointOf(next + i).ToLocalPosition(), Vector3.down, query, RayLength);
				}
				RaycastCommand.ScheduleBatch(rays, results, 32, 1).Complete();
				for (int i = 0; i < count; i++)
				{
					RaycastHit r = results[i];
					heights[next + i] = r.colliderInstanceID != 0 ? (short)Mathf.RoundToInt(StartHeight - r.distance) : Nothing;
				}
			}
			finally
			{
				rays.Dispose();
				results.Dispose();
			}
			next += count;
			double ms = watch.Elapsed.TotalMilliseconds;
			// slowly up, quickly down, so it stays at about a millisecond a frame
			batch = ms > BudgetMs ? Mathf.Max(64, (int)(batch * Math.Max(0.5, BudgetMs / ms))) : Mathf.Min(16384, batch + batch / 8 + 8);
		}

		private static GlobalPosition PointOf(int i)
		{
			return new GlobalPosition((i % width + 0.5f) / width * sizeX - sizeX / 2f, StartHeight, (i / width + 0.5f) / height * sizeY - sizeY / 2f);
		}

		private static void Finish()
		{
			short[] measured = heights;
			string name = map;
			int w = width, h = height;
			float seconds = Time.unscaledTime - startedAt;
			heights = null;
			packing = name;   // before the map is free again, or a page that asks now would start it a second time
			map = null;
			wanted = false;
			ThreadPool.QueueUserWorkItem(_ =>
			{
				try
				{
					byte[] packed = Pack(measured, w, h);
					lock (done) done[name] = packed;
					Plugin.Log.LogInfo($"NOTacMap: measured the heights of '{name}' ({w} x {h} points, {seconds:0.0} s, {packed.Length / 1024} KB).");
				}
				catch (Exception ex)
				{
					failed = name;
					Plugin.Log.LogWarning("NOTacMap: the heights of the map could not be packed: " + ex.Message);
				}
				finally
				{
					packing = null;
				}
			});
		}

		private static byte[] Pack(short[] values, int w, int h)
		{
			var raw = new byte[8 + values.Length * 2];
			Buffer.BlockCopy(new[] { w, h }, 0, raw, 0, 8);
			Buffer.BlockCopy(values, 0, raw, 8, values.Length * 2);
			using (var stream = new MemoryStream())
			{
				using (var zip = new GZipStream(stream, System.IO.Compression.CompressionLevel.Fastest, true)) zip.Write(raw, 0, raw.Length);
				return stream.ToArray();
			}
		}
	}
}
