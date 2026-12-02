using BepInEx;
using BepInEx.Configuration;
using CozyCanvas.Utilities;
using CozyComforts.Modules.Interface;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace CozyComforts.Modules.LocalPlayer
{
    public class Waypoint
    {
        public string Name;
        public Vector3 Position;
        public float Yaw;
    }
    internal class WaypointStore : IModule
    {
        private readonly string waypointsFile = Path.Combine(Paths.ConfigPath, "CozyComforts.waypoints.txt");
        public List<Waypoint> Waypoints = new List<Waypoint>();

        public void Register(ConfigFile config)
        {
            Load();

            MainMenu.Add("Waypoints", builder =>
            {
                builder.AddButton("Save current position", () =>
                {
                    AddWaypoint("");
                    builder.Refresh();
                });

                foreach (Waypoint waypoint in Waypoints.ToList())
                {
                    builder.AddButtonRow(waypoint.Name, () => Teleport(waypoint), "X", () =>
                    {
                        Remove(waypoint);
                        builder.Refresh();
                    });
                }
            });
        }

        private void Load()
        {
            try
            {
                if (!File.Exists(waypointsFile))
                {
                    return;
                }

                foreach (string line in File.ReadAllLines(waypointsFile))
                {
                    string[] fields = line.Split('\t');
                    if (fields.Length == 5 && ToFloat(fields[1], out float x) && ToFloat(fields[2], out float y) && ToFloat(fields[3], out float z) && ToFloat(fields[4], out float yaw))
                    {
                        Waypoints.Add(new Waypoint { Name = fields[0], Position = new Vector3(x, y, z), Yaw = yaw });
                    }
                }

                Plugin.Log.LogInfo($"Loaded {Waypoints.Count} waypoints");
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Failed to load waypoints\n{ex}");
            }
        }

        private static bool ToFloat(string text, out float value) => float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);

        public bool Save()
        {
            try
            {
                var builder = new StringBuilder();
                foreach (Waypoint waypoint in Waypoints)
                {
                    string name = waypoint.Name.Replace('\t', ' ').Replace('\n', ' ').Replace('\r', ' ');
                    builder.Append($"{name}\t{waypoint.Position.x:R}\t{waypoint.Position.y:R}\t{waypoint.Position.z:R}\t{waypoint.Yaw:R}\n");
                }

                File.WriteAllText(waypointsFile, builder.ToString());
                return true;
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError($"Failed to save waypoints to {waypointsFile}\n{ex}");
                return false;
            }
        }
        public bool AddWaypoint(string name)
        {
            var movement = GameExtension.LocalMovement;
            if (movement == null) return false;

            Waypoints.Add(new Waypoint
            {
                Name = string.IsNullOrWhiteSpace(name) ? $"Waypoint {Waypoints.Count + 1}" : name.Trim(),
                Position = movement.transform.position,
                Yaw = movement.transform.eulerAngles.y
            });

            bool saved = Save();
            Plugin.Log.LogInfo($"Waypoint {(saved ? "saved" : "NOT saved")}: {Waypoints[Waypoints.Count - 1].Name} to {movement.transform.position}");
            return saved;
        }
        public void Remove(Waypoint waypoint)
        {
            Waypoints.Remove(waypoint);
            Save();
            Plugin.Log.LogInfo($"Waypoint removed: {waypoint.Name}");
        }
        public bool Teleport(Waypoint waypoint)
        {
            var movement = GameExtension.LocalMovement;
            if (movement == null) return false;

            movement.Teleport(waypoint.Position, Quaternion.Euler(0f, waypoint.Yaw, 0f));
            Plugin.Log.LogInfo($"Teleported to waypoint {waypoint.Name}");
            return true;
        }
    }
}
