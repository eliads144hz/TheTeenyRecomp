using System.IO;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMPro.TextMeshPro))]
public class BuildNumberText : MonoBehaviour
{
	public TextMeshPro textMesh;

	private void Awake()
	{
		// Port-only: show the TheTeenyRecomp version that Setup writes next to the game data; was Application.version
		string text = Application.version;
		try { text = File.ReadAllText(Path.Combine(Application.dataPath, "theteenyrecomp-version.txt")).Trim(); } catch { }
		textMesh.text = "v " + text;
	}
}
