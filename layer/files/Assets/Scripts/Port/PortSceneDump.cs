using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;

// PORTDEBUG-TEMP: env PORT_SCENEDUMP=1 loads each scene the port changed and writes every object's serialized values
// (TeenyTitans_Data/portdump-<name>.txt), plus the port-changed prefabs. Diffing the dump of the Unity build against the
// converted build lists the port's data changes the converter does not carry.
public class PortSceneDump : MonoBehaviour
{
	private static readonly string[] Scenes = { "Battle", "Challenge", "CityTest", "PreBattle", "ShopTest", "TitanTower", "Tournament" };
	private static readonly string[] Prefabs = { "prefabs/gui/LoadingScreenCover", "prefabs/gui/Discount_PopUp_Shop", "prefabs/gui/tutorial/TutorialManager",
		"prefabs/gui/tutorial/Tutorial_Header", "prefabs/gui/tutorial/Tutorial_PopUp", "prefabs/gui/tutorial/Tutorial_PopUp_Shop", "prefabs/shop/NewFigureRevealScreen" };
	private static readonly Regex Ids = new Regex("\"instanceID\":-?[0-9]+");

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		if (Environment.GetEnvironmentVariable("PORT_SCENEDUMP") == null)
		{
			return;
		}
		GameObject go = new GameObject("@PortSceneDump");
		DontDestroyOnLoad(go);
		go.AddComponent<PortSceneDump>();
	}

	private IEnumerator Start()
	{
		yield return new WaitForSecondsRealtime(3f);
		foreach (string p in Prefabs)
		{
			GameObject g = Resources.Load<GameObject>(p);
			StringBuilder sb = new StringBuilder();
			if (g != null)
			{
				Walk(g.transform, "", sb);
			}
			Write("prefab-" + p.Replace('/', '_'), sb);
		}
		foreach (string s in Scenes)
		{
			StringBuilder sb = new StringBuilder();
			SceneManager.sceneLoaded += Grab;
			grab = sb;
			SceneManager.LoadScene(s);
			yield return null;
			yield return null;
			SceneManager.sceneLoaded -= Grab;
			Write(s, sb);
		}
		Debug.Log("[PortSceneDump] done");
	}

	private StringBuilder grab;

	private void Grab(Scene scene, LoadSceneMode mode)
	{
		foreach (GameObject root in scene.GetRootGameObjects())
		{
			Walk(root.transform, "", grab);
		}
	}

	private static void Write(string name, StringBuilder sb)
	{
		File.WriteAllText(Path.Combine(Application.dataPath, "portdump-" + name + ".txt"), sb.ToString());
	}

	private static void Walk(Transform t, string parent, StringBuilder sb)
	{
		string path = parent + "/" + t.name + "#" + t.GetSiblingIndex();
		sb.Append(path).Append(" active=").Append(t.gameObject.activeSelf).Append(" pos=").Append(t.localPosition.ToString("F2"))
			.Append(" rot=").Append(t.localEulerAngles.ToString("F1")).Append(" scale=").Append(t.localScale.ToString("F3")).Append('\n');
		foreach (Component c in t.GetComponents<Component>())
		{
			if (c == null || c is Transform)
			{
				continue;
			}
			string v;
			if (c is MonoBehaviour)
			{
				v = Ids.Replace(JsonUtility.ToJson(c), "\"instanceID\":0") + " enabled=" + ((MonoBehaviour)c).enabled;
			}
			else if (c is BoxCollider2D)
			{
				BoxCollider2D b = (BoxCollider2D)c;
				v = "size=" + b.size.ToString("F2") + " offset=" + b.offset.ToString("F2") + " enabled=" + b.enabled;
			}
			else if (c is BoxCollider)
			{
				BoxCollider b = (BoxCollider)c;
				v = "size=" + b.size.ToString("F2") + " center=" + b.center.ToString("F2") + " enabled=" + b.enabled;
			}
			else if (c is Camera)
			{
				Camera cam = (Camera)c;
				v = "ortho=" + cam.orthographic + " size=" + cam.orthographicSize + " fov=" + cam.fieldOfView + " depth=" + cam.depth + " mask=" + cam.cullingMask + " rect=" + cam.rect + " enabled=" + cam.enabled;
			}
			else if (c is Renderer)
			{
				Renderer r = (Renderer)c;
				StringBuilder m = new StringBuilder();
				foreach (Material mat in r.sharedMaterials)
				{
					m.Append(mat == null ? "null" : mat.name + "(" + (mat.shader == null ? "?" : mat.shader.name) + ")").Append(',');
				}
				v = "enabled=" + r.enabled + " mats=" + m;
			}
			else
			{
				v = "";
			}
			sb.Append("  ").Append(c.GetType().Name).Append(' ').Append(v).Append('\n');
		}
		for (int i = 0; i < t.childCount; i++)
		{
			Walk(t.GetChild(i), path, sb);
		}
	}
}
