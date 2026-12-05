using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using DG.Tweening;
using TouchScript.Gestures;
using UnityEngine;

[SelectionBase]
public class CityCharacter : MonoBehaviour
{
	public Transform model;

	public AEControllerTk2d animator;

	public PathNode startNode;

	public MoveSwipeType moveSwipeType = MoveSwipeType.Screen;

	public float angleThreshold = 45f;

	public float turningForgiveness = 0.35f;

	public float turningForgivenessMoving = 0.15f;

	public float minInputDistance = 5f;

	public float moveSpeed = 2f;

	public bool useMinInputDistance = true;

	public TapGesture tapGesture;

	public CameraPinchZoomer pinchZoomer;

	public string[] districtChangedVOBeach;

	public string[] districtChangedVODowntown;

	public string[] districtChangedVOPrison;

	public string[] districtChangedVOShady;

	public string[] districtChangedVOUptown;

	public string[] dayStartedVO;

	public string[] nightStartedVO;

	private float extraRayDist = 18.5f;

	private float baseMoveSpeed;

	private PathNode _currentNode;

	private PathNode _prevNode;

	private List<PathConnection> _curPath;

	private List<PathNode> allNodes;

	private bool pathingToTarget;

	private Tweener moveTween;

	private Tweener moveTween2;

	private bool isZooming;

	private tk2dUIItem touchStartedOnButton;

	private GameObject flashSaleParticle;

	private bool interactiveDestinationQueued;

	private Action interactiveDestinationCallback;

	private PathNode interactiveDestinationNode;

	private bool pathingToTemporaryWaypoint;

	private List<PathNode> waypointGroup = new List<PathNode>(2);

	private string[] tapSFXRegular = new string[4] { "sfx_controls_tap_regualr_1", "sfx_controls_tap_regualr_2", "sfx_controls_tap_regualr_3", "sfx_controls_tap_regualr_4" };

	private string[] tapSFXSand = new string[4] { "sfx_controls_tap_sand_1", "sfx_controls_tap_sand_2", "sfx_controls_tap_sand_3", "sfx_controls_tap_sand_4" };

	private string[] tapSFXWater = new string[4] { "sfx_controls_tap_water_1", "sfx_controls_tap_water_2", "sfx_controls_tap_water_3", "sfx_controls_tap_water_4" };

	private string[] robinIdleVO = new string[10] { "sfx_vo_robin_city_idle1_kpr", "sfx_vo_robin_city_idle1_kpr", "sfx_vo_robin_city_idle2_kpr", "sfx_vo_robin_city_idle3_kpr", "sfx_vo_robin_city_idle4_kpr", "sfx_vo_robin_city_idle5_kpr", "sfx_vo_robin_city_idle6_kpr", "sfx_vo_robin_city_idle7_kpr1", "sfx_vo_robin_city_idle7_kpr2", "sfx_vo_robin_city_idle8_kpr" };

	private float delayOnIdleVO = 120f;

	private CityController _cityController;

	private FlashSaleController _flashSaleController;

	private Collider[] hitResults = new Collider[10];

	private float lastHitCheck;

	private float hitCheckDT = 0.1f;

	private float idleSFXTimer;

	private IEnumerator boostDurationCoroutine;

	private bool allowInput = true;

	private bool allowTapToMove = true;

	private CityController cityController
	{
		get
		{
			if (_cityController == null && CityController.instance != null)
			{
				_cityController = CityController.instance;
			}
			return _cityController;
		}
	}

	private FlashSaleController flashSaleController
	{
		get
		{
			if (_flashSaleController == null && FlashSaleController.instance != null)
			{
				_flashSaleController = FlashSaleController.instance;
			}
			return _flashSaleController;
		}
	}

	public static CharacterName RobinType
	{
		get
		{
			return RobinIsDogbin() ? CharacterName.DogRobin : CharacterName.Robin;
		}
	}

	public PathNode CurrentNode
	{
		get
		{
			return _currentNode;
		}
	}

	public bool IsMoving
	{
		get
		{
			return moveTween != null;
		}
	}

	public bool AllowInput
	{
		get
		{
			return allowInput;
		}
		set
		{
			allowInput = value;
		}
	}

	public bool AllowTapToMove
	{
		get
		{
			return allowTapToMove;
		}
		set
		{
			allowTapToMove = value;
		}
	}

	private void Awake()
	{
		_curPath = new List<PathConnection>();
	}

	[DebuggerHidden]
	private IEnumerator Start()
	{
		baseMoveSpeed = moveSpeed;
		allNodes = cityController.allNodes;
		GameObject tapEffect = ObjectPool.GetObjectFromResource("Prefabs/City/Tap_Particle_01", Vector3.zero, true);
		ObjectPool.PoolObject(tapEffect, false);
		SwipeManager.instance.SwipeOccurred += HandleSwipeOccurred;
		CityButtonEventHelper.instance.tk2dUIItemOnDown += Handletk2dUIItemOnDown;
		CityButtonEventHelper.instance.tk2dUIItemOnRelease += Handletk2dUIItemOnRelease;
		StartCoroutine(DelayedOnDistrictChanged());
		cityController.communicator.StartDayTime += HandleDayNightChanged;
		cityController.communicator.StartNightTime += HandleDayNightChanged;
		idleSFXTimer = delayOnIdleVO;
		UpdateStartNode();
		animator.animatorTk2d.useCachedSprites = true;
		animator.Play("idle_stop");
		animator.AddToQueue("idle");
		GetComponent<TransformLink>().ignoreDisable = true;
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		UpdateStartNode();
	}

	[DebuggerHidden]
	private IEnumerator DelayedOnDistrictChanged()
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		cityController.OnDistrictChanged += HandleDistrictChanged;
	}

	public static bool RobinIsDogbin()
	{
		if (TournamentController.initDefinition != null && TournamentController.initDefinition.district == CityDistrictType.Downtown)
		{
			return true;
		}
		return SaveUtility.GetInt("ROBIN_IS_DOGBIN") == 1;
	}

	public void UpdateStartNode()
	{
		startNode = null;
		PathNode closest = null;
		float closestDist = float.PositiveInfinity;
		for (int i = 0; i < allNodes.Count; i++)
		{
			PathNode node = allNodes[i];
			float dist = Vector3.Distance(node.transform.position, base.transform.position);
			if (dist < closestDist && node.gameObject.activeInHierarchy)
			{
				closest = node;
				closestDist = dist;
			}
		}
		if (closest != null)
		{
			startNode = closest;
		}
		if (startNode != null)
		{
			_currentNode = startNode;
			_prevNode = startNode;
			base.transform.position = _currentNode.transform.position;
			if (_currentNode.forceStop && _currentNode.uiItem != null)
			{
				_currentNode.uiItem.enabled = true;
			}
		}
	}

	private void OnEnable()
	{
		tapGesture.Tapped += HandleTapped;
		pinchZoomer.ZoomStarted += HandleZoomStarted;
		pinchZoomer.ZoomFinished += HandleZoomFinished;
	}

	private void OnDisable()
	{
		tapGesture.Tapped -= HandleTapped;
		pinchZoomer.ZoomStarted -= HandleZoomStarted;
		pinchZoomer.ZoomFinished -= HandleZoomFinished;
		isZooming = false;
	}

	private void Handletk2dUIItemOnDown(tk2dUIItem uiItem)
	{
		touchStartedOnButton = uiItem;
	}

	private void Handletk2dUIItemOnRelease(tk2dUIItem uiItem)
	{
		StartCoroutine("DelayTouchStartNull");
	}

	[DebuggerHidden]
	private IEnumerator DelayTouchStartNull()
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		touchStartedOnButton = null;
	}

	private void HandleTapped(object sender, EventArgs e)
	{
		if (PortFlags.Has("-portdebug")) UnityEngine.Debug.Log("[PortInput] CityCharacter.HandleTapped startedOnButton=" + touchStartedOnButton); // PORTDEBUG-TEMP
		if (touchStartedOnButton != null && !touchStartedOnButton.gameObject.name.Equals("MagnifyingGlass_Button"))
		{
			return;
		}
		cityController.mySquad.HideNow();
		Ray ray = cityController.pinchZoomer.thisCamera.ScreenPointToRay(tapGesture.ScreenPosition);
		float enter = 0f;
		Plane plane = new Plane(Vector3.up, base.transform.position);
		plane.Raycast(ray, out enter);
		RaycastHit[] hits = Physics.RaycastAll(ray, enter);
		bool tappedButton = false;
		for (int i = 0; i < hits.Length; i++)
		{
			RaycastHit hit = hits[i];
			if (hit.collider != null)
			{
				tk2dUIItem item = hit.collider.GetComponent<tk2dUIItem>();
				if (item != null && item.enabled)
				{
					if (hit.collider.GetComponent<CityGlint>() != null)
					{
						StopMove(true, true);
					}
					tappedButton = true;
					break;
				}
			}
		}
		Camera uiCamera = null;
		for (int j = 0; j < 2; j++)
		{
			if (j == 1)
			{
				uiCamera = cityController.guiCamera2;
			}
			else if (j == 0)
			{
				uiCamera = GUICamera.instance.camera;
			}
			Vector2 uiPoint = uiCamera.ScreenToWorldPoint(tapGesture.ScreenPosition);
			Collider2D uiCollider = Physics2D.OverlapPoint(uiPoint, LayerMask.GetMask("UI"));
			if (uiCollider != null)
			{
				tk2dUIItem uiItem = uiCollider.GetComponent<tk2dUIItem>();
				if (uiItem != null && uiItem.enabled)
				{
					tappedButton = true;
					break;
				}
			}
		}
		bool magnifyingGlass = false;
		if (touchStartedOnButton != null)
		{
			magnifyingGlass = touchStartedOnButton.gameObject.name == "MagnifyingGlass_Button";
			tappedButton = tappedButton && !magnifyingGlass;
		}
		Vector3 tapPoint = ray.GetPoint(enter);
		if (PortFlags.Has("-portdebug")) UnityEngine.Debug.Log("[PortInput] gates allowInput=" + allowInput + " tappedButton=" + tappedButton + " dist=" + Vector3.Distance(tapPoint, base.transform.position) + " zoomedOut=" + cityController.pinchZoomer.isZoomedOut + " dialogue=" + (DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy) + " allowTap=" + allowTapToMove + " popup=" + cityController.communicator.PopUpActive + " title=" + TitleScreenController.instance.titleScreenActive + " rewards=" + CityReward.instance.showingRewards + " hits=" + hits.Length + " enter=" + enter + " node=" + (_currentNode ? _currentNode.name : "null")); // PORTDEBUG-TEMP
		if (!allowInput || tappedButton)
		{
			return;
		}
		if (Vector3.Distance(tapPoint, base.transform.position) <= 0.35f || magnifyingGlass || cityController.pinchZoomer.isZoomedOut || (DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy) || !allowTapToMove || cityController.communicator.PopUpActive || TitleScreenController.instance.titleScreenActive || CityReward.instance.showingRewards)
		{
			StopMove(true, true);
			return;
		}
		string particleName = "Tap_Particle_01";
		Ray ray2 = cityController.pinchZoomer.thisCamera.ScreenPointToRay(tapGesture.ScreenPosition);
		RaycastHit hitInfo;
		GameObject tapParticle = null;
		Vector3 particlePosition = tapPoint;
		if (Physics.Raycast(ray2, out hitInfo, enter + extraRayDist, LayerMask.GetMask("Buildings", "TapSurface")) && hitInfo.collider != null)
		{
			int layer = hitInfo.collider.gameObject.layer;
			int tapSurfaceLayer = LayerMask.NameToLayer("TapSurface");
			if (layer == tapSurfaceLayer)
			{
				TapSurface tapSurface = hitInfo.collider.GetComponent<TapSurface>();
				if (tapSurface != null)
				{
					if (tapSurface.surfaceType == TapSurfaceType.City)
					{
						particleName = "Tap_Particle_01";
					}
					else if (tapSurface.surfaceType == TapSurfaceType.Water)
					{
						particleName = "Tap_Particle_Water";
					}
					else if (tapSurface.surfaceType == TapSurfaceType.Beach)
					{
						particleName = "Tap_Particle_Beach";
					}
				}
			}
			tapParticle = ObjectPool.GetObjectFromResource("Prefabs/City/" + particleName, Vector3.zero, true);
			if (layer == tapSurfaceLayer)
			{
				tapParticle.transform.rotation = Quaternion.identity;
			}
			else
			{
				particlePosition = hitInfo.point;
				Vector3 upDirection = (hitInfo.normal == Vector3.back) ? Vector3.up : Vector3.forward;
				tapParticle.transform.rotation = Quaternion.LookRotation(hitInfo.normal, upDirection);
			}
		}
		if (tapParticle == null)
		{
			tapParticle = ObjectPool.GetObjectFromResource("Prefabs/City/" + particleName, Vector3.zero, true);
			tapParticle.transform.rotation = Quaternion.identity;
		}
		tapParticle.transform.position = particlePosition;
		string tapSFX = string.Empty;
		string[] sfxSet = null;
		if (hitInfo.collider != null)
		{
			TapSurface tapSurface2 = hitInfo.collider.GetComponent<TapSurface>();
			if (tapSurface2 == null)
			{
				if (hitInfo.collider.gameObject.layer == LayerMask.NameToLayer("Buildings"))
				{
					sfxSet = tapSFXRegular;
				}
			}
			else if (tapSurface2.surfaceType == TapSurfaceType.City)
			{
				sfxSet = tapSFXRegular;
			}
			else if (tapSurface2.surfaceType == TapSurfaceType.Water)
			{
				sfxSet = tapSFXWater;
			}
			else if (tapSurface2.surfaceType == TapSurfaceType.Beach)
			{
				sfxSet = tapSFXSand;
			}
		}
		else
		{
			sfxSet = tapSFXRegular;
		}
		if (sfxSet != null)
		{
			tapSFX = sfxSet[UnityEngine.Random.Range(0, sfxSet.Length)];
		}
		if (!string.IsNullOrEmpty(tapSFX))
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/" + tapSFX, GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		MoveToTappedPoint(tapPoint);
	}

	private void HandleZoomStarted()
	{
		// Port-only: the mouse-wheel zoom (CameraPinchZoomer.Update) can start before any tap, when tapGesture has no
		// position (NaN) and HandleTapped would raycast from NaN ("Screen position out of view frustum").
		if (TouchScript.TouchManager.IsInvalidPosition(tapGesture.ScreenPosition)) { isZooming = true; return; }
		HandleTapped(null, null);
		isZooming = true;
	}

	private void HandleZoomFinished()
	{
		isZooming = false;
	}

	private void HandleDistrictChanged(CityDistrictType curDistrict)
	{
		if (GFAudioManager.instance == null || cityController.IsCityVOPlaying() || UnityEngine.Random.value > 0.5f || TitleScreenController.instance.titleScreenActive || flashSaleController.FlashSaleActive || flashSaleController.IntroSequenceActive || DayNightCard.instance.isActive)
		{
			return;
		}
		if ((DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy) || cityController.communicator.PopUpActive || GFAudioManager.instance.IsGroupMuted(GFAudioManager.VOICEOVER_GROUP))
		{
			return;
		}
		string clip = string.Empty;
		string[] clips = null;
		switch (curDistrict)
		{
		case CityDistrictType.Downtown:
			clips = districtChangedVODowntown;
			break;
		case CityDistrictType.Uptown:
			clips = districtChangedVOUptown;
			break;
		case CityDistrictType.Beach:
			clips = districtChangedVOBeach;
			break;
		case CityDistrictType.Shady:
			clips = districtChangedVOShady;
			break;
		case CityDistrictType.Prison:
			clips = districtChangedVOPrison;
			break;
		}
		if (clips != null && clips.Length >= 1)
		{
			clip = clips[UnityEngine.Random.Range(0, clips.Length)];
		}
		if (!string.IsNullOrEmpty(clip))
		{
			AudioSource voSource = GFAudioManager.instance.PlayClipFromResources("Audio/VO/" + clip, GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0f, false, false);
			cityController.RegisterCityVO(voSource);
		}
	}

	private void HandleDayNightChanged()
	{
		if (GFAudioManager.instance == null || UnityEngine.Random.value > 0.5f || cityController.IsCityVOPlaying() || TitleScreenController.instance.titleScreenActive || flashSaleController.FlashSaleActive || flashSaleController.IntroSequenceActive)
		{
			return;
		}
		if ((DialogueTree.instance != null && DialogueTree.instance.isConverstationPlaying) || cityController.communicator.PopUpActive)
		{
			return;
		}
		string[] clips = cityController.communicator.isDayTime ? dayStartedVO : nightStartedVO;
		string clip = clips[UnityEngine.Random.Range(0, clips.Length)];
		AudioSource voSource = GFAudioManager.instance.PlayClipFromResources("Audio/VO/" + clip, GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0f, false, false);
		cityController.RegisterCityVO(voSource);
	}

	private void Update()
	{
		if (TitleScreenController.instance != null && TitleScreenController.instance.titleScreenActive)
		{
			return;
		}
		if (Time.time - lastHitCheck > hitCheckDT)
		{
			lastHitCheck = Time.time;
			for (int i = 0; i < hitResults.Length; i++)
			{
				hitResults[i] = null;
			}
			Physics.OverlapBoxNonAlloc(base.transform.position + new Vector3(0f, 0.2f, 0f), new Vector3(0.1f, 0.2f, 0.1f), hitResults, Quaternion.identity, LayerMask.GetMask("Pickup"), QueryTriggerInteraction.Collide);
			for (int j = 0; j < hitResults.Length; j++)
			{
				if (hitResults[j] != null)
				{
					CityPickup pickup = hitResults[j].GetComponent<CityPickup>();
					if (pickup != null)
					{
						pickup.Collected();
					}
				}
			}
		}
		idleSFXTimer -= Time.deltaTime;
		if (idleSFXTimer <= 0f)
		{
			idleSFXTimer = delayOnIdleVO;
			if (!cityController.IsCityVOPlaying() && !TitleScreenController.instance.titleScreenActive && !flashSaleController.FlashSaleActive && !flashSaleController.IntroSequenceActive && !DayNightCard.instance.isActive && (DialogueTree.instance == null || !DialogueTree.instance.gameObject.activeInHierarchy) && !cityController.communicator.PopUpActive && !GFAudioManager.instance.IsGroupMuted(GFAudioManager.VOICEOVER_GROUP))
			{
				AudioSource voSource = GFAudioManager.instance.PlayClipFromResources("Audio/VO/" + robinIdleVO[UnityEngine.Random.Range(0, robinIdleVO.Length)], GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0f, false, false);
				cityController.RegisterCityVO(voSource);
			}
		}
		if (interactiveDestinationQueued && !IsNodeOnPath(interactiveDestinationNode))
		{
			interactiveDestinationQueued = false;
			interactiveDestinationCallback = null;
		}
	}

	private void LateUpdate()
	{
		if (pathingToTemporaryWaypoint)
		{
			CheckTempWaypointStatus();
		}
	}

	private void CheckTempWaypointStatus()
	{
		PathNode targetNode = waypointGroup[0];
		if (targetNode == null || IsNodeOnPath(targetNode))
		{
			return;
		}
		for (int i = 0; i < targetNode.connectedNodes.Count; i++)
		{
			targetNode.connectedNodes[i].RemoveConnectedNode(targetNode);
		}
		if (allNodes.Contains(targetNode))
		{
			allNodes.Remove(targetNode);
		}
		UnityEngine.Object.Destroy(targetNode.gameObject);
		waypointGroup.Remove(targetNode);
		pathingToTemporaryWaypoint = false;
	}

	private void HandleSwipeOccurred(SwipeResult result)
	{
		if (isZooming || pinchZoomer.isZoomedOut || touchStartedOnButton != null || !allowInput || cityController.communicator.PopUpActive || CityReward.instance.showingRewards)
		{
			return;
		}
		cityController.mySquad.HideNow();
		string[] swipeSFX = GameManager.instance.gameSettings.swipeSFX;
		if (swipeSFX != null && swipeSFX.Length > 0)
		{
			GFAudioManager.instance.PlayClipFromResources("Audio/SFX/" + swipeSFX[UnityEngine.Random.Range(0, swipeSFX.Length)], GFAudioManager.SFX_GROUP, string.Empty, 1f, 0f, false, false);
		}
		portKeyWalk = false;
		if (moveSwipeType == MoveSwipeType.World)
		{
			Move(Mathf.Atan2(result.worldEnd.z - result.worldStart.z, result.worldEnd.x - result.worldStart.x) * 57.29578f, true);
		}
		else if (moveSwipeType == MoveSwipeType.Screen)
		{
			Move(Mathf.Atan2(result.end2D.y - result.start2D.y, result.end2D.x - result.start2D.x) * 57.29578f, true);
		}
		else if (!Move(Mathf.Atan2(result.end2D.y - result.start2D.y, result.end2D.x - result.start2D.x) * 57.29578f, true))
		{
			Move(Mathf.Atan2(result.worldEnd.z - result.worldStart.z, result.worldEnd.x - result.worldStart.x) * 57.29578f, true);
		}
	}

	// Port-only: WASD/arrow keys walk like a swipe, in a direction relative to the camera (x right, y up on screen).
	public bool PortKeyMove(Vector2 dir)
	{
		if (isZooming || pinchZoomer.isZoomedOut || touchStartedOnButton != null || !allowInput || cityController.communicator.PopUpActive || CityReward.instance.showingRewards || TitleScreenController.instance.titleScreenActive || (DialogueTree.instance != null && DialogueTree.instance.gameObject.activeInHierarchy))
		{
			return false;
		}
		Vector3 right = pinchZoomer.thisCamera.transform.right;
		right.y = 0f;
		Vector3 world = right.normalized * dir.x + Vector3.Cross(right, Vector3.up).normalized * dir.y;
		cityController.mySquad.HideNow();
		// Streets run diagonally on screen, so pick the street out of the node closest to the key direction
		// (within 80 degrees) instead of requiring the game's narrow swipe angle.
		float wanted = Mathf.Atan2(world.z, world.x) * 57.29578f;
		float angle = wanted;
		PathNode from = _currentNode;
		float best = 80f;
		bool found = false;
		for (int i = 0; from != null && i < from.connectedNodes.Count && i < from.angles.Count; i++)
		{
			float diff = Mathf.Abs(Mathf.DeltaAngle(from.angles[i], wanted));
			if (diff < best && from.connectedNodes[i].gameObject.activeInHierarchy)
			{
				best = diff;
				angle = from.angles[i];
				found = true;
			}
		}
		bool moved = (found || from == null) && Move(angle, true);
		portKeyWalk |= moved;
		return moved;
	}

	// Port-only: set while walking by keys, so Robin stops at the next node instead of following the street on his own.
	private bool portKeyWalk;

	private bool Move(float angle, bool fromSwipe = false)
	{
		PathConnection connection = FindConnectedNode(_currentNode, angle);
		if (!fromSwipe && connection.end == null)
		{
			return false;
		}
		if (moveTween == null)
		{
			if (connection.end == null)
			{
				PathNode turnNode = null;
				connection = null;
				for (int i = 0; i < _currentNode.connectedNodes.Count; i++)
				{
					PathNode possibleNodeTemp = _currentNode.connectedNodes[i];
					float forgiveness = turningForgiveness;
					if (_currentNode.overrideTurningForgiveness)
					{
						TurningForgivenessOverrideData overrideData = _currentNode.turningForgivenessOverrideData.Find((TurningForgivenessOverrideData x) => x.pathNode == possibleNodeTemp);
						if (overrideData != null)
						{
							forgiveness = overrideData.turningForgiveness;
						}
					}
					if (!(_currentNode.GetDistanceToConnectedNode(possibleNodeTemp) <= forgiveness))
					{
						continue;
					}
					PathConnection turnConnection = FindConnectedNode(possibleNodeTemp, angle);
					if (turnConnection.end != null && (turnNode == null || !(_currentNode.GetDistanceToConnectedNode(turnNode) <= _currentNode.GetDistanceToConnectedNode(possibleNodeTemp))))
					{
						turnNode = possibleNodeTemp;
						connection = turnConnection;
					}
				}
				if (turnNode == null)
				{
					return false;
				}
				_curPath.Clear();
				_curPath.Add(new PathConnection(turnNode));
			}
			else
			{
				_curPath.Clear();
			}
			_curPath.Add(connection);
			CheckPath();
			return true;
		}
		PathConnection prevConnection = FindConnectedNode(_prevNode, angle);
		if (prevConnection.end != null && prevConnection.end != _currentNode)
		{
			float forgiveness2 = turningForgivenessMoving;
			if (_prevNode.overrideTurningForgiveness)
			{
				TurningForgivenessOverrideData overrideData2 = _prevNode.turningForgivenessOverrideData.Find((TurningForgivenessOverrideData x) => x.pathNode == prevConnection.end);
				if (overrideData2 != null)
				{
					forgiveness2 = overrideData2.turningForgiveness;
				}
			}
			if (Vector3.Distance(base.transform.position, _prevNode.transform.position) <= forgiveness2)
			{
				moveTween.Kill(false);
				moveTween = null;
				_curPath.Clear();
				_curPath.Add(new PathConnection(_prevNode));
				_curPath.Add(prevConnection);
				CheckPath();
				return true;
			}
		}
		if (connection.end == null)
		{
			return false;
		}
		if (connection.end == _prevNode)
		{
			moveTween.Kill(false);
			moveTween = null;
			_curPath.Clear();
			_curPath.Add(connection);
			CheckPath();
			return true;
		}
		if (useMinInputDistance && minInputDistance < Vector3.Distance(base.transform.position, _currentNode.transform.position))
		{
			return false;
		}
		if (_curPath.Contains(connection))
		{
			return false;
		}
		float currentAngle = Mathf.Atan2(_currentNode.transform.position.z - base.transform.position.z, _currentNode.transform.position.x - base.transform.position.x);
		float nextAngle = Mathf.Atan2(connection.end.transform.position.z - _currentNode.transform.position.z, connection.end.transform.position.x - _currentNode.transform.position.x);
		if (fromSwipe)
		{
			pathingToTarget = false;
			_curPath.Clear();
		}
		if (_currentNode != connection.end && angleThreshold * 0.5f < Mathf.Abs(nextAngle * 57.29578f - currentAngle * 57.29578f))
		{
			_curPath.Add(connection);
		}
		return true;
	}

	private void OnMoveUpdate()
	{
		float elapsed = moveTween.ElapsedPercentage(true);
		if (elapsed <= 0.98f && !float.IsNaN(elapsed))
		{
			return;
		}
		if (moveTween2 != null)
		{
			moveTween2.Kill(false);
		}
		moveTween2 = base.transform.DOMove(_currentNode.transform.position, moveSpeed, false).SetSpeedBased().SetEase(Ease.Linear)
			.OnComplete(delegate
			{
				moveTween2 = null;
			});
		moveTween.Kill(false);
		OnMoveComplete();
	}

	private void OnMoveComplete()
	{
		moveTween = null;
		if (!Tutorial.IgnoreNotifyReachedNode && Tutorial.instance != null)
		{
			Tutorial.instance.NotifyReachedNode(_currentNode);
		}
		PathNode reachedNode = _currentNode;
		if (portKeyWalk && !reachedNode.forceStop)
		{
			// Port-only: key walking goes node by node; PortKeyMove calls again while the key is held.
			portKeyWalk = false;
			_curPath.Clear();
			animator.Play("idle");
			SaveUtility.SetString("PlayerPosition", base.transform.position.ToString(), false);
			return;
		}
		portKeyWalk = false;
		if (!reachedNode.forceStop || (pathingToTarget && _curPath.Count != 0))
		{
			if (!CheckPath() && !Move(Mathf.Atan2(_currentNode.transform.position.z - _prevNode.transform.position.z, _currentNode.transform.position.x - _prevNode.transform.position.x) * 57.29578f, false))
			{
				bool moved = false;
				if (_currentNode.connectedNodes.Count == 2)
				{
					for (int i = 0; i < 2; i++)
					{
						if (_currentNode.connectedNodes[i] != _prevNode)
						{
							moved = Move(_currentNode.angles[i], false);
							break;
						}
					}
				}
				if (!moved)
				{
					animator.Play("idle");
				}
			}
		}
		else
		{
			bool npcInactive = false;
			if (_currentNode.uiItem != null)
			{
				CityNPC cityNPC = _currentNode.uiItem.gameObject.GetComponent<CityNPC>();
				if (cityNPC != null)
				{
					bool inactiveAtDay = (cityNPC.timeOfDay == TimeOfDay.Both || cityNPC.timeOfDay == TimeOfDay.Day) && !cityController.communicator.isDayTime;
					npcInactive = inactiveAtDay;
					if (cityNPC.timeOfDay == TimeOfDay.Both || cityNPC.timeOfDay == TimeOfDay.Night)
					{
						npcInactive = cityController.communicator.isDayTime || inactiveAtDay;
					}
				}
			}
			bool keepMoving = (!(flashSaleController != null)) ? npcInactive : (npcInactive || flashSaleController.FlashSaleActive);
			if (!keepMoving)
			{
				_curPath.Clear();
				if (moveTween2 != null)
				{
					moveTween2.Kill(false);
				}
				animator.Play("idle");
				SaveUtility.SetString("PlayerPosition", base.transform.position.ToString(), false);
				if (_currentNode.uiItem != null)
				{
					_currentNode.uiItem.enabled = true;
				}
			}
			else if (!CheckPath())
			{
				Move(Mathf.Atan2(_currentNode.transform.position.z - _prevNode.transform.position.z, _currentNode.transform.position.x - _prevNode.transform.position.x) * 57.29578f, false);
			}
		}
		if (interactiveDestinationQueued && reachedNode == interactiveDestinationNode)
		{
			Action callback = interactiveDestinationCallback;
			interactiveDestinationQueued = false;
			if (callback != null)
			{
				callback();
			}
			interactiveDestinationCallback = null;
		}
	}

	public void StopMove(bool animate = true, bool savePosition = true)
	{
		if (moveTween == null)
		{
			return;
		}
		moveTween.Kill(false);
		moveTween = null;
		if (moveTween2 != null)
		{
			moveTween2.Kill(false);
		}
		if (animate)
		{
			animator.Play("idle");
		}
		PathNode stopNode = new GameObject("StopNode").AddComponent<PathNode>();
		stopNode.transform.position = base.transform.position;
		stopNode.isTemporary = true;
		stopNode.distToSource = float.PositiveInfinity;
		stopNode.visited = false;
		int prevToCurrentIndex = _prevNode.connectedNodes.IndexOf(_currentNode);
		int currentToPrevIndex = _currentNode.connectedNodes.IndexOf(_prevNode);
		if (prevToCurrentIndex == -1 || currentToPrevIndex == -1 || currentToPrevIndex > _currentNode.angles.Count - 1 || prevToCurrentIndex > _prevNode.angles.Count - 1)
		{
			return;
		}
		stopNode.AddConnectedNode(_currentNode, _prevNode.angles[prevToCurrentIndex], Vector3.Distance(_currentNode.transform.position, stopNode.transform.position));
		stopNode.AddConnectedNode(_prevNode, _currentNode.angles[currentToPrevIndex], Vector3.Distance(_prevNode.transform.position, stopNode.transform.position));
		_currentNode.AddConnectedNode(stopNode, _currentNode.angles[_currentNode.connectedNodes.IndexOf(_prevNode)], Vector3.Distance(stopNode.transform.position, _currentNode.transform.position));
		_prevNode.AddConnectedNode(stopNode, _prevNode.angles[_prevNode.connectedNodes.IndexOf(_currentNode)], Vector3.Distance(stopNode.transform.position, _prevNode.transform.position));
		if (_currentNode.isTemporary)
		{
			stopNode.SetBackupNode(_currentNode.connectedNodes.Find((PathNode x) => x != _prevNode));
		}
		allNodes.Add(stopNode);
		_currentNode = stopNode;
		_curPath.Clear();
		if (savePosition)
		{
			SaveUtility.SetString("PlayerPosition", base.transform.position.ToString(), false);
		}
	}

	private bool CheckPath()
	{
		if (moveTween != null || _curPath.Count < 1)
		{
			return false;
		}
		PathConnection nextConnection = _curPath.Shift();
		if (_currentNode.isTemporary)
		{
			if (waypointGroup.Contains(_currentNode) && pathingToTemporaryWaypoint)
			{
				pathingToTemporaryWaypoint = false;
			}
			if (_currentNode.connectedNodes.Count < 2)
			{
				if (_currentNode.connectedNodes.Count >= 1 && _currentNode.connectedNodes[0] == nextConnection.end)
				{
					float angle = Mathf.Atan2(base.transform.position.z - nextConnection.end.transform.position.z, base.transform.position.x - nextConnection.end.transform.position.x);
					int index = nextConnection.end.angles.IndexOf(angle * 57.29578f);
					if (index != -1)
					{
						_prevNode = nextConnection.end.connectedNodes[index];
					}
					else
					{
						UnityEngine.Debug.LogFormat("***Recovered from error but could not find a replacement prevNode. CharacterPos: {0}  Next Connection End: {1} (Relevant to above Temporary Node Custom Error)", base.transform.position, nextConnection.end);
					}
				}
				else
				{
					UnityEngine.Debug.Log("***Recovered from error but current node, " + _currentNode.gameObject.name + ", is not connected to ANY nodes.", _currentNode.gameObject);
				}
			}
			else
			{
				int otherIndex = (_currentNode.connectedNodes[0] == nextConnection.end) ? 1 : 0;
				PathNode otherNode = _currentNode.connectedNodes[otherIndex];
				if (otherNode.isTemporary)
				{
					int index2 = otherNode.GetIndexOfConnectedNodeAtAngle(_currentNode.angles[otherIndex], 0.1f);
					if (index2 != -1)
					{
						_prevNode = otherNode.connectedNodes[index2];
					}
				}
				else
				{
					_prevNode = otherNode;
				}
			}
			for (int i = 0; i < _currentNode.connectedNodes.Count; i++)
			{
				_currentNode.connectedNodes[i].RemoveConnectedNode(_currentNode);
			}
			allNodes.Remove(_currentNode);
			if (_currentNode.gameObject != null && !waypointGroup.Contains(_currentNode))
			{
				UnityEngine.Object.Destroy(_currentNode.gameObject);
			}
		}
		else
		{
			if (_currentNode.forceStop && _currentNode.uiItem != null)
			{
				_currentNode.uiItem.enabled = false;
			}
			_prevNode = _currentNode;
		}
		_currentNode = nextConnection.end;
		if (nextConnection.end.triggersMusic != null && (flashSaleController == null || !flashSaleController.FlashSaleActive))
		{
			AudioClip clip = _currentNode.triggersMusic;
			if (!cityController.communicator.isDayTime && _currentNode.triggersMusicNighttime != null)
			{
				clip = _currentNode.triggersMusicNighttime;
			}
			cityController.PlayMusic(clip, true);
		}
		Vector3 targetPos = nextConnection.end.transform.position;
		Vector3 myPos = base.transform.position;
		float dx = Mathf.Abs(targetPos.x - myPos.x);
		float dz = Mathf.Abs(targetPos.z - myPos.z);
		if (dx > 0.1f && base.transform.position.x > nextConnection.end.transform.position.x)
		{
			animator.Play("run_side");
			if (animator.isFlipped)
			{
				animator.isFlipped = false;
			}
		}
		else if (dx > 0.1f && nextConnection.end.transform.position.x > base.transform.position.x)
		{
			animator.Play("run_side");
			if (!animator.isFlipped)
			{
				animator.isFlipped = true;
			}
		}
		else if (dz > 0.1f && nextConnection.end.transform.position.z > base.transform.position.z)
		{
			animator.Play("run_back");
			if (animator.isFlipped)
			{
				animator.isFlipped = false;
			}
		}
		else if (dz > 0.1f && base.transform.position.z > nextConnection.end.transform.position.z)
		{
			animator.Play("run_front");
			if (animator.isFlipped)
			{
				animator.isFlipped = false;
			}
		}
		if (PortFlags.Has("-portdebug")) UnityEngine.Debug.Log("[PortInput] walk -> " + nextConnection.end.name + " left=" + _curPath.Count); // PORTDEBUG-TEMP
		if (nextConnection.curveWaypoints.Length < 1 && Vector3.Distance(base.transform.position, _currentNode.transform.position) < 0.001f)
		{
			// Port-only: a zero-length leg (the path always starts at the node Robin stands on) gives DOTween a
			// zero-duration speed-based tween whose OnUpdate never fires here, leaving IsMoving stuck; finish it now.
			OnMoveComplete();
			return true;
		}
		if (nextConnection.curveWaypoints.Length < 1)
		{
			moveTween = base.transform.DOMove(_currentNode.transform.position, moveSpeed, false).SetSpeedBased().SetEase(Ease.Linear)
				.OnUpdate(OnMoveUpdate);
		}
		else
		{
			moveTween = base.transform.DOPath(nextConnection.curveWaypoints, moveSpeed, PathType.CatmullRom, PathMode.Ignore, 5, null).SetLookAt(0.01f, null, null).SetSpeedBased()
				.SetEase(Ease.Linear)
				.OnComplete(OnMoveComplete);
		}
		return true;
	}

	private PathConnection FindConnectedNode(PathNode startNodeCheck, float angle)
	{
		if (startNodeCheck == null)
		{
			return new PathConnection(null);
		}
		PathNode end = null;
		float bestDiff = 0f;
		int count = startNodeCheck.connectedNodes.Count;
		for (int i = 0; i < count && i <= startNodeCheck.angles.Count - 1; i++)
		{
			float diff = startNodeCheck.angles[i] - angle;
			if (diff >= 180f)
			{
				diff = 360f - diff;
			}
			else if (diff <= -180f)
			{
				diff += 360f;
			}
			else if (diff < 0f)
			{
				diff = 0f - diff;
			}
			if (!(diff <= angleThreshold * 0.5f) || (!(diff < bestDiff) && !(end == null)))
			{
				continue;
			}
			if (!startNodeCheck.connectedNodes[i].gameObject.activeInHierarchy)
			{
				if (i < 2 && Tutorial.instance != null)
				{
					Tutorial.instance.NotifyReachedDeactivatedNode();
				}
			}
			else
			{
				end = startNodeCheck.connectedNodes[i];
				bestDiff = diff;
			}
		}
		return new PathConnection(end);
	}

	private void MoveToTappedPoint(Vector3 tapPoint)
	{
		portKeyWalk = false;
		StopMove(false, false);
		PathNode nearestNode = cityController.GetNearestPathNodeToPosition(tapPoint, true);
		List<KeyValuePair<Vector3, PathNode>> candidates = new List<KeyValuePair<Vector3, PathNode>>();
		for (int i = 0; i < nearestNode.connectedNodes.Count; i++)
		{
			PathNode node = nearestNode.connectedNodes[i];
			if (node.isTemporary || !node.gameObject.activeInHierarchy)
			{
				continue;
			}
			Vector3 a = nearestNode.transform.position;
			Vector3 b = node.transform.position;
			float ab = Vector3.Distance(a, b);
			float tb = Vector3.Distance(tapPoint, b);
			float ta = Vector3.Distance(tapPoint, a);
			Vector3 point = Vector3.zero;
			float angleA = Mathf.Acos((ab * ab + ta * ta - tb * tb) / ((ab + ab) * ta));
			float angleB = Mathf.Acos((ab * ab + tb * tb - ta * ta) / ((ab + ab) * tb)) * 57.29578f;
			if (angleA * 57.29578f <= 90f)
			{
				point = b;
				if (angleB <= 90f)
				{
					float s = (ab + tb + ta) * 0.5f;
					float area = Mathf.Sqrt((s - ta) * (s - tb) * s * (s - ab));
					float height = (area + area) / ab;
					float along = Mathf.Sqrt(ta * ta - height * height);
					point = along * (b - a).normalized + a;
				}
			}
			else
			{
				point = (angleB <= 90f) ? a : b;
			}
			candidates.Add(new KeyValuePair<Vector3, PathNode>(point, node));
		}
		Vector3 bestPoint = Vector3.zero;
		PathNode bestNode = null;
		float bestDist = float.PositiveInfinity;
		foreach (KeyValuePair<Vector3, PathNode> candidate in candidates)
		{
			float dist = Vector3.Distance(tapPoint, candidate.Key);
			if (dist < bestDist)
			{
				bestNode = candidate.Value;
				bestPoint = candidate.Key;
				bestDist = dist;
			}
		}
		if (bestNode == null)
		{
			StopMove(true, true);
			return;
		}
		waypointGroup.Insert(0, new GameObject("TemporaryWaypointNode").AddComponent<PathNode>());
		PathNode waypoint = waypointGroup[0];
		waypoint.transform.position = bestPoint;
		waypoint.isTemporary = true;
		waypoint.distToSource = float.PositiveInfinity;
		waypoint.visited = false;
		waypoint.SetForceStop(true);
		if (_currentNode.isTemporary && _currentNode.IsNodeConnectedOrBackup(nearestNode) && _currentNode.IsNodeConnectedOrBackup(bestNode))
		{
			float currentToNearest = Vector3.Distance(_currentNode.transform.position, nearestNode.transform.position);
			float waypointToNearest = Vector3.Distance(waypoint.transform.position, nearestNode.transform.position);
			if (waypointToNearest <= currentToNearest)
			{
				float currentToBest = Vector3.Distance(_currentNode.transform.position, bestNode.transform.position);
				float waypointToBest = Vector3.Distance(waypoint.transform.position, bestNode.transform.position);
				if (currentToBest < waypointToBest)
				{
					waypoint.AddConnectedNode(_currentNode);
					waypoint.AddConnectedNode(nearestNode);
					_currentNode.AddConnectedNode(waypoint);
					nearestNode.AddConnectedNode(waypoint);
					waypoint.SetBackupNode(bestNode);
				}
			}
			else
			{
				waypoint.AddConnectedNode(_currentNode);
				waypoint.AddConnectedNode(bestNode);
				_currentNode.AddConnectedNode(waypoint);
				bestNode.AddConnectedNode(waypoint);
				waypoint.SetBackupNode(nearestNode);
			}
		}
		else
		{
			waypoint.AddConnectedNode(nearestNode);
			waypoint.AddConnectedNode(bestNode);
			nearestNode.AddConnectedNode(waypoint);
			bestNode.AddConnectedNode(waypoint);
		}
		allNodes.Add(waypoint);
		pathingToTemporaryWaypoint = true;
		for (int j = waypointGroup.Count - 1; j > 0; j--)
		{
			PathNode oldWaypoint = waypointGroup[j];
			if (oldWaypoint != null && oldWaypoint != _currentNode)
			{
				foreach (PathNode connectedNode in oldWaypoint.connectedNodes)
				{
					connectedNode.RemoveConnectedNode(oldWaypoint);
				}
				if (allNodes.Contains(oldWaypoint))
				{
					allNodes.Remove(oldWaypoint);
				}
				UnityEngine.Object.Destroy(oldWaypoint.gameObject);
			}
			waypointGroup.RemoveAt(j);
		}
		GameObject indicator = ObjectPool.GetObjectFromResource("Prefabs/City/Tap_WaypointIndicator", Vector3.zero, true);
		indicator.GetComponent<TapWaypointIndicator>().Init(this, waypoint);
		MoveToNode(waypoint);
	}

	public bool MoveToNode(PathNode targetNode)
	{
		StopMove(false, false);
		PathNode sourceNode = _currentNode;
		if (sourceNode == null)
		{
			return false;
		}
		sourceNode.distToSource = 0f;
		int count = allNodes.Count;
		bool reachedTarget = false;
		while (!reachedTarget)
		{
			PathNode current = null;
			float minDist = float.PositiveInfinity;
			for (int i = 0; i < count; i++)
			{
				PathNode node = allNodes[i];
				float dist = node.distToSource;
				if (dist < minDist && !node.visited && node.gameObject.activeInHierarchy)
				{
					current = node;
					minDist = dist;
					if (dist == 0f)
					{
						break;
					}
				}
			}
			if (current == null)
			{
				animator.Play("idle");
				ResetAllNodePathingFields();
				return false;
			}
			current.visited = true;
			for (int j = 0; j < current.connectedNodes.Count && !reachedTarget; j++)
			{
				PathNode neighbor = current.connectedNodes[j];
				float newDist = current.distToSource + current.distances[j];
				if (newDist < neighbor.distToSource)
				{
					neighbor.distToSource = newDist;
				}
				reachedTarget = neighbor == targetNode;
			}
		}
		for (int k = 0; k < count; k++)
		{
			allNodes[k].visited = false;
		}
		List<PathNode> path = new List<PathNode>();
		path.Add(targetNode);
		targetNode.visited = true;
		PathNode step = targetNode;
		bool backtrackFailed = false;
		PathNode best;
		while (true)
		{
			best = null;
			float bestDist = float.PositiveInfinity;
			for (int l = 0; l < step.connectedNodes.Count; l++)
			{
				PathNode neighbor2 = step.connectedNodes[l];
				float dist2 = neighbor2.distToSource;
				if (dist2 < bestDist && !neighbor2.visited)
				{
					best = neighbor2;
					bestDist = dist2;
				}
			}
			if (best == null)
			{
				backtrackFailed = true;
				break;
			}
			best.visited = true;
			path.Add(best);
			step = best;
			if (best == sourceNode)
			{
				break;
			}
		}
		if (!backtrackFailed && best.isTemporary)
		{
			path.Remove(best);
		}
		int pathCount = path.Count;
		if (pathCount != 0)
		{
			path.Reverse();
			_curPath.Clear();
			for (int m = 0; m < pathCount; m++)
			{
				_curPath.Add(new PathConnection(path[m]));
			}
			ResetAllNodePathingFields();
			pathingToTarget = true;
			CheckPath();
			return true;
		}
		ResetAllNodePathingFields();
		return false;
	}

	public bool MoveToNode2(PathNode targetNode)
	{
		StopMove(true, true);
		PathNode sourceNode = _currentNode;
		if (sourceNode == null)
		{
			return false;
		}
		sourceNode.distToSource = 0f;
		int count = allNodes.Count;
		List<PathNode> openNodes = new List<PathNode>();
		openNodes.Add(sourceNode);
		List<PathNode> path = null;
		while (path == null)
		{
			PathNode current = null;
			float minDist = float.PositiveInfinity;
			for (int i = 0; i < openNodes.Count; i++)
			{
				PathNode node = openNodes[i];
				float dist = node.distToSource;
				if (dist < minDist && !node.visited && node.gameObject.activeInHierarchy)
				{
					current = node;
					minDist = dist;
				}
			}
			if (current == null)
			{
				ResetAllNodePathingFields();
				return false;
			}
			current.visited = true;
			bool reachedTarget = false;
			for (int j = 0; j < current.connectedNodes.Count; j++)
			{
				PathNode neighbor = current.connectedNodes[j];
				float newDist = current.distToSource + current.distances[j];
				openNodes.Add(neighbor);
				if (newDist < neighbor.distToSource)
				{
					neighbor.distToSource = newDist;
					reachedTarget = neighbor == targetNode;
				}
				if (reachedTarget)
				{
					path = new List<PathNode>();
					path.Add(targetNode);
					break;
				}
			}
		}
		PathNode step = targetNode;
		bool backtrackFailed = false;
		PathNode best;
		while (true)
		{
			best = null;
			float bestDist = float.PositiveInfinity;
			for (int k = 0; k < step.connectedNodes.Count; k++)
			{
				PathNode neighbor2 = step.connectedNodes[k];
				float dist2 = neighbor2.distToSource;
				if (dist2 < bestDist)
				{
					best = neighbor2;
					bestDist = dist2;
				}
			}
			if (best == null)
			{
				backtrackFailed = true;
				break;
			}
			path.Add(best);
			if (best == sourceNode)
			{
				break;
			}
			step = best;
		}
		if (!backtrackFailed && best.isTemporary)
		{
			path.Remove(best);
		}
		int pathCount = path.Count;
		if (pathCount != 0)
		{
			path.Reverse();
			_curPath.Clear();
			for (int l = 0; l < pathCount; l++)
			{
				_curPath.Add(new PathConnection(path[l]));
			}
			ResetAllNodePathingFields();
			pathingToTarget = true;
			CheckPath();
			return true;
		}
		ResetAllNodePathingFields();
		return false;
	}

	public bool MoveToInteractiveNode(PathNode targetNode, Action onReachedDestination)
	{
		if (targetNode == null)
		{
			UnityEngine.Debug.LogError("MoveToInteractiveNode was given a NULL target node!");
			return false;
		}
		interactiveDestinationCallback = onReachedDestination;
		interactiveDestinationNode = targetNode;
		interactiveDestinationQueued = true;
		return MoveToNode(targetNode);
	}

	public bool CanReachNode(PathNode targetNode)
	{
		if (_currentNode == null)
		{
			return false;
		}
		Queue<PathNode> queue = new Queue<PathNode>();
		queue.Enqueue(_currentNode);
		bool reachable = false;
		while (!reachable)
		{
			PathNode node = (queue.Count < 1) ? null : queue.Dequeue();
			if (node == null)
			{
				break;
			}
			node.visited = true;
			for (int i = 0; i < node.connectedNodes.Count; i++)
			{
				PathNode neighbor = node.connectedNodes[i];
				if (!neighbor.visited && neighbor.gameObject.activeInHierarchy)
				{
					if (neighbor == targetNode)
					{
						reachable = true;
						break;
					}
					queue.Enqueue(neighbor);
				}
			}
		}
		for (int j = 0; j < allNodes.Count; j++)
		{
			allNodes[j].visited = false;
		}
		return reachable;
	}

	public List<PathNode> GetReachableNodes()
	{
		if (_currentNode == null)
		{
			return null;
		}
		_currentNode.distToSource = 0f;
		int count = allNodes.Count;
		List<PathNode> reachable = new List<PathNode>();
		while (true)
		{
			PathNode current = null;
			float minDist = float.PositiveInfinity;
			for (int i = 0; i < count; i++)
			{
				PathNode node = allNodes[i];
				float dist = node.distToSource;
				if (dist < minDist && !node.visited && node.gameObject.activeInHierarchy)
				{
					current = node;
					minDist = dist;
					if (dist == 0f)
					{
						break;
					}
				}
			}
			if (current == null)
			{
				break;
			}
			current.visited = true;
			reachable.Add(current);
			for (int j = 0; j < current.connectedNodes.Count; j++)
			{
				PathNode neighbor = current.connectedNodes[j];
				float newDist = current.distToSource + current.distances[j];
				if (newDist < neighbor.distToSource)
				{
					neighbor.distToSource = newDist;
				}
			}
		}
		ResetAllNodePathingFields();
		return reachable;
	}

	private void ResetAllNodePathingFields()
	{
		for (int i = 0; i < allNodes.Count; i++)
		{
			allNodes[i].distToSource = float.PositiveInfinity;
			allNodes[i].visited = false;
		}
	}

	public bool IsNodeOnPath(PathNode targetNode)
	{
		if (targetNode == null)
		{
			return false;
		}
		if (_currentNode == targetNode)
		{
			return true;
		}
		return _curPath.Find((PathConnection connection) => connection.end == targetNode) != null;
	}

	public void SetPosition(PathNode targetNode)
	{
		_currentNode = targetNode;
		_prevNode = targetNode;
		base.transform.position = _currentNode.transform.position;
		if (_currentNode.forceStop && _currentNode.uiItem != null)
		{
			_currentNode.uiItem.enabled = true;
		}
	}

	public void SetMoveSpeed(float newSpeed)
	{
		moveSpeed = newSpeed;
		if (moveTween != null && moveTween.IsPlaying())
		{
			moveTween.Kill(false);
			moveTween = base.transform.DOMove(_currentNode.transform.position, moveSpeed, false).SetSpeedBased().SetEase(Ease.Linear)
				.OnUpdate(OnMoveUpdate);
			if (moveTween2 != null)
			{
				moveTween2.Kill(false);
			}
		}
		animator.timeScale = baseMoveSpeed * moveSpeed;
		string currentClipName = animator.currentClip.name;
		animator.Play("idle");
		animator.Play(currentClipName);
	}

	public void CollectedFlashSaleBoost(FlashSaleBoostPickup.BoostType boostType)
	{
		float delay;
		switch (boostType)
		{
		case FlashSaleBoostPickup.BoostType.Negative:
			if (flashSaleParticle != null && flashSaleParticle.gameObject.activeInHierarchy)
			{
				ObjectPool.PoolObject(flashSaleParticle, false);
			}
			delay = GameManager.instance.flashSaleSettings.slowDownDuration;
			SetMoveSpeed(GameManager.instance.flashSaleSettings.moveSpeedSlowDown);
			break;
		case FlashSaleBoostPickup.BoostType.Normal:
			if (flashSaleParticle == null || !flashSaleParticle.gameObject.activeInHierarchy)
			{
				flashSaleParticle = ObjectPool.GetObjectFromResource("Prefabs/FlashSale/FlashSale_ParticleTrail_Particle System", Vector3.zero, true);
				flashSaleParticle.transform.parent = base.transform;
				flashSaleParticle.transform.localPosition = animator.transform.localPosition;
			}
			if (!cityController.IsCityVOPlaying())
			{
				AudioSource voSource = GFAudioManager.instance.PlayClipFromResources("Audio/VO/sfx_vo_robin_flashsale5_kpr", GFAudioManager.VOICEOVER_GROUP, string.Empty, 1f, 0f, false, false);
				cityController.RegisterCityVO(voSource);
			}
			delay = GameManager.instance.flashSaleSettings.boostDuration;
			SetMoveSpeed(GameManager.instance.flashSaleSettings.moveSpeedBoost);
			break;
		default:
			delay = 0f;
			break;
		}
		if (boostDurationCoroutine != null)
		{
			StopCoroutine(boostDurationCoroutine);
		}
		boostDurationCoroutine = SetMoveSpeedDelayed(GameManager.instance.flashSaleSettings.moveSpeedBase, delay);
		StartCoroutine(boostDurationCoroutine);
	}

	[DebuggerHidden]
	private IEnumerator SetMoveSpeedDelayed(float newMoveSpeed, float delay)
	{
		float timer = delay;
		while (timer > 0f)
		{
			timer -= Time.deltaTime;
			yield return null;
		}
		ObjectPool.PoolObject(flashSaleParticle, false);
		if (flashSaleController.FlashSaleActive || flashSaleController.IntroSequenceActive)
		{
			SetMoveSpeed(newMoveSpeed);
		}
	}

	public void FlashSaleEnded(float originalMoveSpeed)
	{
		if (boostDurationCoroutine != null)
		{
			StopCoroutine(boostDurationCoroutine);
		}
		ObjectPool.PoolObject(flashSaleParticle, false);
		SetMoveSpeed(originalMoveSpeed);
		StopMove(true, true);
	}
}
