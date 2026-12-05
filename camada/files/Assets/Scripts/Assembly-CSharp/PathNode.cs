using System.Collections.Generic;
using UnityEngine;

public class PathNode : MonoBehaviour
{
	public bool forceStop;

	public bool tutorialStop;

	public tk2dUIItem uiItem;

	public List<PathNode> connectedNodes;

	public List<float> angles;

	public List<float> distances;

	public AudioClip triggersMusic;

	public AudioClip triggersMusicNighttime;

	public bool overrideTurningForgiveness;

	public List<TurningForgivenessOverrideData> turningForgivenessOverrideData;

	private PathNode backupNode;

	public bool isTemporary { get; set; }

	public float distToSource { get; set; }

	public bool visited { get; set; }

	public PathNode BackupNode
	{
		get
		{
			return backupNode;
		}
	}

	private void Awake()
	{
		if (connectedNodes == null)
		{
			connectedNodes = new List<PathNode>();
		}
		if (angles == null)
		{
			angles = new List<float>();
		}
		if (distances == null)
		{
			distances = new List<float>();
		}
		angles = new List<float>();
		int count = connectedNodes.Count;
		for (int i = 0; i < count; i++)
		{
			Vector3 a = connectedNodes[i].transform.position;
			Vector3 b = base.transform.position;
			angles.Add(Mathf.Atan2(a.z - b.z, a.x - b.x) * 57.29578f);
			distances.Add(Vector3.Distance(base.transform.position, connectedNodes[i].transform.position));
		}
		distToSource = float.PositiveInfinity;
		visited = false;
	}

	private void Reset()
	{
		connectedNodes = new List<PathNode>();
	}

	// not translated: editor-only gizmo drawing
	private void OnDrawGizmos()
	{
	}

	public void AddConnectedNode(PathNode node)
	{
		if (node == null)
		{
			return;
		}
		Vector3 a = node.transform.position;
		Vector3 b = base.transform.position;
		float angle = Mathf.Atan2(a.z - b.z, a.x - b.x) * 57.29578f;
		float distance = Vector3.Distance(base.transform.position, node.transform.position);
		AddConnectedNode(node, angle, distance);
	}

	public void AddConnectedNode(PathNode node, float newAngle, float newDistance)
	{
		if (!connectedNodes.Contains(node))
		{
			connectedNodes.Add(node);
			angles.Add(newAngle);
			distances.Add(newDistance);
		}
	}

	public void RemoveConnectedNode(PathNode node)
	{
		if (!connectedNodes.Contains(node))
		{
			return;
		}
		int index = connectedNodes.IndexOf(node);
		connectedNodes.Remove(node);
		angles.RemoveAt(index);
		distances.RemoveAt(index);
		if (isTemporary && node.isTemporary && backupNode != null)
		{
			AddConnectedNode(backupNode);
			if (!backupNode.connectedNodes.Contains(this))
			{
				backupNode.AddConnectedNode(this);
			}
		}
	}

	public void SetBackupNode(PathNode node)
	{
		backupNode = node;
	}

	public float GetDistanceToConnectedNode(PathNode node)
	{
		if (connectedNodes.Contains(node))
		{
			int index = connectedNodes.IndexOf(node);
			if (index >= 0 && index < distances.Count)
			{
				return distances[connectedNodes.IndexOf(node)];
			}
		}
		return -1f;
	}

	public void SetForceStop(bool shouldForceStop)
	{
		forceStop = shouldForceStop;
	}

	public int GetIndexOfConnectedNodeAtAngle(float angle, float tolerance = 0.01f)
	{
		for (int i = 0; i < angles.Count; i++)
		{
			if (Mathf.Abs(angles[i] - angle) < tolerance)
			{
				return i;
			}
		}
		return -1;
	}

	public bool IsNodeConnectedOrBackup(PathNode node)
	{
		if (node == null)
		{
			return false;
		}
		if (connectedNodes.Contains(node))
		{
			return true;
		}
		return backupNode == node;
	}
}
