using BepInEx;
using UnityEngine;

namespace StickFightWeaponMenu
{
    [BepInPlugin("com.cheat.weaponswitcher", "Pure Weapon Spawner", "1.0.0")]
    public class MainMod : BaseUnityPlugin
    {
        private bool showMenu = false;
        private Vector2 scrollPosition = Vector2.zero;
        private readonly string[] weapons = new string[] { "AK47", "Minigun", "M16", "Glock", "Deagle", "Pistol", "Shotgun", "DoubleShotgun", "LaserRifle", "Sniper", "RocketLauncher", "SnakeLauncher", "SnakeMini", "BlinkDagger" };

        void Update() { if (Input.GetKeyDown(KeyCode.F1)) showMenu = !showMenu; }
        void OnGUI()
        {
            if (!showMenu) return;
            Rect menuRect = new Rect(Screen.width / 2 - 150, Screen.height / 2 - 200, 300, 400);
            GUILayout.BeginArea(menuRect, GUI.skin.box);
            GUILayout.Label("<b>=== WEAPON SPAWNER ===</b>", GUILayout.Width(280));
            scrollPosition = GUILayout.BeginScrollView(scrollPosition, GUILayout.Width(280), GUILayout.Height(340));
            foreach (string name in weapons) { if (GUILayout.Button(name, GUILayout.Height(30))) SpawnWeapon(name); }
            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }
        private void SpawnWeapon(string name)
        {
            Player p = FindObjectOfType<Player>();
            if (p != null) WeaponHandler.Instance.SpawnWeapon(name, p.transform.position);
        }
    }
}
