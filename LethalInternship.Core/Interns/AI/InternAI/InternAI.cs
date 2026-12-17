using GameNetcodeStuff;
using LethalInternship.Core.Interns.AI.AStar;
using LethalInternship.Core.Interns.AI.BT;
using LethalInternship.Core.Managers;
using LethalInternship.Core.Utils;
using LethalInternship.SharedAbstractions.Adapters;
using LethalInternship.SharedAbstractions.Constants;
using LethalInternship.SharedAbstractions.Enums;
using LethalInternship.SharedAbstractions.Hooks.PluginLoggerHooks;
using LethalInternship.SharedAbstractions.Interns;
using LethalInternship.SharedAbstractions.PluginRuntimeProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;
using Component = UnityEngine.Component;
using Object = UnityEngine.Object;
using Vector3 = UnityEngine.Vector3;

namespace LethalInternship.Core.Interns.AI
{
    /// <summary>
    /// AI for the intern.
    /// </summary>
    /// <remarks>
    /// The AI is a component attached to the <c>GameObject</c> parent of the <c>PlayerControllerB</c> for the intern.<br/>
    /// For moving the AI has a agent that pathfind to the next node each game loop,
    /// the component moves by itself, detached from the body and the body (<c>PlayerControllerB</c>) moves toward it.<br/>
    /// For piloting the body, we use <see cref="NpcController"><c>NpcController</c></see> that has a reference to the body (<c>PlayerControllerB</c>).<br/>
    /// Then the AI class use its methods to pilot the body using <c>NpcController</c>.
    /// The <c>NpcController</c> is set outside in <see cref="InternManager.InitInternSpawning"><c>InternManager.InitInternSpawning</c></see>.
    /// </remarks>
    public partial class InternAI : EnemyAI, IInternAI
    {
        public INpcController NpcController => npcController;
        public PlayerControllerB Npc => npcController.Npc;
        public IInternIdentity InternIdentity { get => internIdentity; set => internIdentity = value; }

        private GameObject _cachedGo = null!;
        public GameObject GameObject => _cachedGo;
        public new ulong OwnerClientId => base.OwnerClientId;
        public new NetworkObject NetworkObject => base.NetworkObject;
        public Transform Transform => this.transform;

        public int InternId { get; private set; } = -1;

        public IRagdollInternBody RagdollInternBody { get => ragdollInternBody; set => ragdollInternBody = value; }
        public bool IsEnemyDead => base.isEnemyDead;
        public new bool IsSpawned => base.IsSpawned;
        public bool AnimationCoroutineRagdollingRunning => animationCoroutineRagdollingRunning;
        public List<IBodyReplacementBase> ListModelReplacement { get; private set; } = new List<IBodyReplacementBase>();

        private INpcController npcController = null!;
        private IInternIdentity internIdentity = null!;
        private IRagdollInternBody ragdollInternBody = null!;

        public Collider InternBodyCollider = null!;
        private Dictionary<string, Component> dictComponentByCollider = null!;
        private EnumStateControllerMovement StateControllerMovement;
        private float updateDestinationIntervalInternAI;

        private InternNavigator internNavigator = new InternNavigator();

        public LineRendererUtil LineRendererUtil = null!;

        public override void Awake()
        {
            _cachedGo = this.gameObject;

            // Behaviour states
            currentBehaviourStateIndex = -1;
        }

        public void AdaptController(PlayerControllerB playerControllerB)
        {
            npcController = new NpcController(playerControllerB);
        }

        /// <summary>
        /// Start unity method.
        /// </summary>
        /// <remarks>
        /// The agent is initialized here
        /// </remarks>
        public override void Start()
        {
            // AIIntervalTime
            AIIntervalTime = 0.3f;

            try
            {
                gameObject.GetComponentInChildren<EnemyAICollisionDetect>().mainScript = this;
                agent = gameObject.GetComponentInChildren<NavMeshAgent>();
                agent.enabled = false;
                skinnedMeshRenderers = gameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
                meshRenderers = gameObject.GetComponentsInChildren<MeshRenderer>();
                if (creatureAnimator == null)
                {
                    creatureAnimator = gameObject.GetComponentInChildren<Animator>();
                }
                thisNetworkObject = gameObject.GetComponentInChildren<NetworkObject>();
                path1 = new NavMeshPath();
                openDoorSpeedMultiplier = enemyType.doorSpeedMultiplier;
            }
            catch (Exception arg)
            {
                PluginLoggerHook.LogError?.Invoke(string.Format("Error when initializing intern variables for {0} : {1}", gameObject.name, arg));
            }
        }

        /// <summary>
        /// Initialization of the field.
        /// </summary>
        /// <remarks>
        /// This method is used as an initialization and re-initialization too.
        /// </remarks>
        public void Init(EnumSpawnAnimation enumSpawnAnimation)
        {
            InternId = Array.IndexOf(InternManager.Instance.AllInternAIs, this);

            // Doors
            doorLocksArray = FindObjectsByType<DoorLock>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);

            // Important colliders
            InitImportantColliders();

            // Model replacements
            ListModelReplacement.Clear();

            // Grabbableobject
            InternManager.Instance.RegisterItems();

            // Init controller
            NpcController.Awake();

            // Refresh billboard position
            StartCoroutine(WaitSecondsForChangeSuitToApply());

            // Health
            MaxHealth = InternIdentity.HpMax;
            NpcController.Npc.health = MaxHealth;
            healthRegenerateTimerMax = 100f / MaxHealth;
            NpcController.Npc.healthRegenerateTimer = healthRegenerateTimerMax;

            // AI init
            ventAnimationFinished = true;
            isEnemyDead = false;
            enabled = true;
            addPlayerVelocityToDestination = 3f;
            enemyType.WaterType = EnemyWaterType.Amphibious;
            this.agent.areaMask = -1;

            // Behavior tree
            BTController = new BTController(this);
            this.PointOfInterest = null;

            // Body collider
            InternBodyCollider = NpcController.Npc.GetComponentInChildren<Collider>();

            // Intern voice
            InitInternVoiceComponent();
            UpdateInternVoiceEffects();

            // Weapon item holder
            if (WeaponHolderTransform == null)
            {
                GameObject weaponHolderGameObject = new GameObject("InternWeaponHolder");
                Transform parentWeaponHolder = NpcController.Npc.gameObject.transform.Find("ScavengerModel/metarig/spine/spine.001/spine.002/spine.003");
                weaponHolderGameObject.transform.SetParent(parentWeaponHolder);
                weaponHolderGameObject.transform.localPosition = new Vector3(0f, 0f, -0.3f);
                WeaponHolderTransform = weaponHolderGameObject.transform;
            }

            // Load items (only weapon for now)
            // After init of WeaponHolderTransform
            if (base.IsServer)
            {
                if (internIdentity.ItemsInInventory.Length > 0)
                {
                    int itemID = internIdentity.ItemsInInventory[0];
                    if (itemID <= StartOfRound.Instance.allItemsList.itemsList.Count)
                    {
                        GameObject gameObject = Object.Instantiate<GameObject>(StartOfRound.Instance.allItemsList.itemsList[itemID].spawnPrefab, StartOfRound.Instance.propsContainer);
                        GrabbableObject grabbableObject = gameObject.GetComponent<GrabbableObject>();
                        gameObject.GetComponent<NetworkObject>().Spawn(false);

                        SpawnWeaponToHoldWhenSpawningClientRpc(grabbableObject.NetworkObject);
                    }
                }
            }

            // Line renderer used for debugging stuff
            LineRendererUtil = new LineRendererUtil(20, transform);

            TeleportAgentAIAndBody(NpcController.Npc.transform.position);
            StateControllerMovement = EnumStateControllerMovement.FollowAgent;

            // Spawn animation
            spawnAnimationCoroutine = BeginInternSpawnAnimation(enumSpawnAnimation);
        }

        private void InitImportantColliders()
        {
            if (dictComponentByCollider == null)
            {
                dictComponentByCollider = new Dictionary<string, Component>();
            }
            else
            {
                dictComponentByCollider.Clear();
            }

            BridgeTrigger[] bridgeTriggers = FindObjectsByType<BridgeTrigger>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            for (int i = 0; i < bridgeTriggers.Length; i++)
            {
                Component[] bridgePhysicsPartsContainerComponents = bridgeTriggers[i].bridgePhysicsPartsContainer.gameObject.GetComponentsInChildren<Transform>();
                for (int j = 0; j < bridgePhysicsPartsContainerComponents.Length; j++)
                {
                    if (bridgePhysicsPartsContainerComponents[j].name == "Mesh")
                    {
                        continue;
                    }

                    if (!dictComponentByCollider.ContainsKey(bridgePhysicsPartsContainerComponents[j].name))
                    {
                        dictComponentByCollider.Add(bridgePhysicsPartsContainerComponents[j].name, bridgeTriggers[i]);
                    }
                }
            }

            //foreach (var a in dictComponentByCollider)
            //{
            //    PluginLoggerHook.LogDebug?.Invoke($"dictComponentByCollider {a.Key} {a.Value}");
            //    ComponentUtil.ListAllComponents(((BridgeTrigger)a.Value).bridgePhysicsPartsContainer.gameObject);
            //}
        }

        private void InitInternVoiceComponent()
        {
            if (creatureVoice == null)
            {
                foreach (var component in gameObject.GetComponentsInChildren<AudioSource>())
                {
                    if (component.name == "CreatureVoice")
                    {
                        creatureVoice = component;
                        break;
                    }
                }
            }
            if (creatureVoice == null)
            {
                PluginLoggerHook.LogWarning?.Invoke($"Could not initialize intern {InternId} {NpcController.Npc.playerUsername} voice !");
                return;
            }

            NpcController.Npc.currentVoiceChatAudioSource = creatureVoice;
            InternVoice = NpcController.Npc.currentVoiceChatAudioSource;
            InternVoice.enabled = true;
            InternIdentity.Voice.InternID = InternId;
            InternIdentity.Voice.CurrentAudioSource = InternVoice;

            // OccludeAudio
            NpcController.OccludeAudioComponent = creatureVoice.GetComponent<OccludeAudio>();

            // AudioLowPassFilter
            AudioLowPassFilter? audioLowPassFilter = creatureVoice.GetComponent<AudioLowPassFilter>();
            if (audioLowPassFilter == null)
            {
                audioLowPassFilter = creatureVoice.gameObject.AddComponent<AudioLowPassFilter>();
            }
            NpcController.AudioLowPassFilterComponent = audioLowPassFilter;

            // AudioHighPassFilter
            AudioHighPassFilter? audioHighPassFilter = creatureVoice.GetComponent<AudioHighPassFilter>();
            if (audioHighPassFilter == null)
            {
                audioHighPassFilter = creatureVoice.gameObject.AddComponent<AudioHighPassFilter>();
            }
            NpcController.AudioHighPassFilterComponent = audioHighPassFilter;

            // AudioMixerGroup
            if ((int)NpcController.Npc.playerClientId >= SoundManager.Instance.playerVoiceMixers.Length)
            {
                // Because of morecompany, playerVoiceMixers gets somehow resized down
                InternManager.Instance.ResizePlayerVoiceMixers(InternManager.Instance.AllEntitiesCount);
            }
            InternVoice.outputAudioMixerGroup = SoundManager.Instance.playerVoiceMixers[(int)NpcController.Npc.playerClientId];
        }

        [ClientRpc]
        private void SpawnWeaponToHoldWhenSpawningClientRpc(NetworkObjectReference norGrabbableObject)
        {
            norGrabbableObject.TryGet(out NetworkObject networkObjectRagdollGrabbableObject);
            GrabbableObject grabbableObject = networkObjectRagdollGrabbableObject.gameObject.GetComponent<GrabbableObject>();
            grabbableObject.fallTime = 0f;

            this.GrabItem(grabbableObject);
        }


        private void FixedUpdate()
        {
            if (NpcController == null
                || NpcController.Npc == null)
            {
                // Intern AI not init
                return;
            }

            UpdateSurfaceRayCast();

            DebugChangeOutlineLive();
        }

        private void UpdateSurfaceRayCast()
        {
            NpcController.IsTouchingGround = IsTouchingGroundTimedCheck.IsTouchingGround(NpcController.Npc.thisPlayerBody.position);

            // Update current material standing on
            if (NpcController.IsTouchingGround)
            {
                RaycastHit groundRaycastHit = IsTouchingGroundTimedCheck.GetGroundHit(NpcController.Npc.thisPlayerBody.position);
                foreach (var kvp in InternManager.Instance.DictTagSurfaceIndex)
                {
                    if (groundRaycastHit.collider != null
                        && groundRaycastHit.collider.CompareTag(kvp.Key))
                    {
                        NpcController.Npc.currentFootstepSurfaceIndex = kvp.Value;
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Update unity method.
        /// </summary>
        /// <remarks>
        /// The AI does not calculate each frame but use a timer <c>updateDestinationIntervalInternAI</c>
        /// to update every some number of ms.
        /// </remarks>
        public override void Update()
        {
            if (NpcController == null
                || NpcController.Npc == null
                || InternIdentity == null)
            {
                // Intern AI not init
                return;
            }

            // Update identity
            InternIdentity.Hp = NpcController.Npc.isPlayerDead ? 0 : NpcController.Npc.health;

            // Not owner no AI
            if (!IsOwner)
            {
                if (currentSearch.inProgress)
                {
                    StopSearch(currentSearch);
                }

                SetAgent(enabled: false);

                return;
            }

            if (!NpcController.Npc.gameObject.activeSelf
                || !NpcController.Npc.isPlayerControlled
                || isEnemyDead
                || NpcController.Npc.isPlayerDead)
            {
                // Intern dead or
                // Not controlled we do nothing
                SetAgent(enabled: false);
                return;
            }

            // No AI calculation if in special animation
            if (inSpecialAnimation
                || (RagdollInternBody != null && RagdollInternBody.IsRagdollBodyHeld()))
            {
                SetAgent(enabled: false);
                return;
            }

            // No AI calculation if in special animation if climbing ladder or inSpecialInteractAnimation
            if (!NpcController.Npc.isClimbingLadder
                && (NpcController.Npc.inSpecialInteractAnimation || NpcController.Npc.enteringSpecialAnimation))
            {
                SetAgent(enabled: false);
                return;
            }

            // 
            CheckTempCommandFeedbackTimer();

            // No AI when falling
            if (StateControllerMovement == EnumStateControllerMovement.Free)
            {
                SetAgent(enabled: false);
                return;
            }

            if (IsAgentPossible())
            {
                // Agent pathfinding
                SetAgent(enabled: true);
                Npc.thisController.enabled = false;
            }
            else
            {
                SetAgent(enabled: false);
                Npc.thisController.enabled = true;
                // still ai
            }

            // Ai interval time
            if (ShouldDoAIInterval())
            {
                DoAIInterval();
            }
        }

        private bool IsAgentPossible()
        {
            if (Npc.isInElevator
                && !InternManager.Instance.IsShipReachable())
            {
                return false;
            }
            if (isProgressiveTeleporting)
            {
                return false;
            }
            if (InternManager.Instance.IsCurrentMoonCompanyMoon())
            {
                return false;
            }
            if (StartOfRound.Instance.inShipPhase)
            {
                return false;
            }
            return true;
        }

        private bool ShouldDoAIInterval()
        {
            // Update interval timer for AI calculation
            if (updateDestinationIntervalInternAI >= 0f)
            {
                updateDestinationIntervalInternAI -= Time.deltaTime;
                return false;
            }

            if (isEnemyDead
                || npcController == null
                || npcController.Npc == null
                || NpcController.Npc.isPlayerDead
                || (RagdollInternBody != null && RagdollInternBody.IsRagdollBodyHeld()))
            {
                return false;
            }

            if (IsSpawningAnimationRunning())
            {
                return false;
            }

            if (InternManager.Instance.GetCurrentBatch() == (int)Npc.playerClientId)
            {
                //PluginLoggerHook.LogDebug?.Invoke($"Current batch for intern ! id {Npc.playerClientId}");
                return false;
            }

            // Reset time
            updateDestinationIntervalInternAI = AIIntervalTime;
            return true;
        }

        /// <summary>
        /// Where the AI begin its calculations.
        /// </summary>
        /// <remarks>
        /// For the behaviour of the AI, we use a behaviour tree
        /// </remarks>
        public override void DoAIInterval()
        {
            if (DebugConst.SHOW_CONSOLE_DEBUG_BT)
            {
                Debug.Log($"{Npc.playerUsername} Behaviour tree debug -------------------------------");
            }
            BTController.TickTree(AIIntervalTime);

            // Doors
            OpenDoorIfNeeded();
        }

        public void UpdateController()
        {
            if (RagdollInternBody != null
                && RagdollInternBody.IsRagdollBodyHeld())
            {
                return;
            }

            if (NpcController.IsControllerInCruiser)
            {
                return;
            }

            NpcController.Update();
        }

        private void LateUpdate()
        {
            if (NpcController == null
                || NpcController.Npc == null
                || InternIdentity == null)
            {
                // Intern AI not init
                return;
            }

            // Update voice position
            InternVoice.transform.position = NpcController.Npc.gameplayCamera.transform.position;

            // Not owner
            if (!IsOwner)
                return;

            if (!NpcController.Npc.gameObject.activeSelf
                || !NpcController.Npc.isPlayerControlled
                || isEnemyDead
                || NpcController.Npc.isPlayerDead)
            {
                // Intern dead
                return;
            }

            // No if in special animation
            if (inSpecialAnimation
                || (RagdollInternBody != null && RagdollInternBody.IsRagdollBodyHeld()))
            {
                return;
            }

            // No if in special animation if climbing ladder or inSpecialInteractAnimation
            if (!NpcController.Npc.isClimbingLadder
                && (NpcController.Npc.inSpecialInteractAnimation || NpcController.Npc.enteringSpecialAnimation))
            {
                return;
            }

            // Update movement
            bool moveWithNavigator = false;
            if (agent.enabled)
            {
                float x;
                float z;
                if (NpcController.HasToMove)
                {
                    Vector2 vector2 = new Vector2(NpcController.MoveVector.x, NpcController.MoveVector.z);
                    agent.speed = PluginRuntimeProvider.Context.Config.InternSpeed * vector2.magnitude;

                    if (!NpcController.Npc.isClimbingLadder
                        && !NpcController.Npc.inSpecialInteractAnimation
                        && !NpcController.Npc.enteringSpecialAnimation)
                    {
                        // Npc is following ai agent position that follows destination path
                        NpcController.SetTurnBodyTowardsDirectionWithPosition(transform.position);
                    }

                    x = Mathf.Lerp(NpcController.Npc.transform.position.x, transform.position.x, 0.075f);
                    z = Mathf.Lerp(NpcController.Npc.transform.position.z, transform.position.z, 0.075f);
                }
                else
                {
                    SetAgent(enabled: false);
                    x = Mathf.Lerp(NpcController.Npc.transform.position.x + NpcController.MoveVector.x * Time.deltaTime, transform.position.x, 0.075f);
                    z = Mathf.Lerp(NpcController.Npc.transform.position.z + NpcController.MoveVector.z * Time.deltaTime, transform.position.z, 0.075f);
                }

                // Movement free (falling from bridge, jetpack, tulip snake taking off...)
                bool shouldFreeMovement = ShouldFreeMovement();

                // Update position
                if (shouldFreeMovement
                    || StateControllerMovement == EnumStateControllerMovement.Free)
                {
                    StateControllerMovement = EnumStateControllerMovement.Free;
                    //PluginLoggerHook.LogDebug?.Invoke($"{NpcController.Npc.playerUsername} falling ! NpcController.Npc.transform.position {NpcController.Npc.transform.position} MoveVector {NpcController.MoveVector}");
                    NpcController.Npc.transform.position = NpcController.Npc.transform.position + NpcController.MoveVector * Time.deltaTime;

                    // Stop the free falling through the map
                    if (NpcController.Npc.transform.position.y < -500f)
                    {
                        var closestNode = allAINodes.OrderBy(node => (node.transform.position - NpcController.Npc.transform.position).sqrMagnitude)
                                          .FirstOrDefault();
                        if (closestNode != null)
                        {
                            TeleportAgentAIAndBody(closestNode.transform.position);
                        }
                        else
                        {
                            TeleportAgentAIAndBody(this.GetClosestIrlPlayer().transform.position);
                        }
                    }
                }
                else if (StateControllerMovement == EnumStateControllerMovement.FollowAgent)
                {
                    Vector3 aiPosition = transform.position;
                    NpcController.Npc.transform.position = new Vector3(x,
                                                                       aiPosition.y,
                                                                       z);
                    transform.position = aiPosition;
                    NpcController.Npc.ResetFallGravity();
                }

                // Is still falling ?
                if (StateControllerMovement == EnumStateControllerMovement.Free
                    && IsTouchingGroundTimedCheck.IsTouchingGround(NpcController.Npc.thisPlayerBody.position)
                    && !shouldFreeMovement)
                {
                    //PluginLoggerHook.LogDebug?.Invoke($"{NpcController.Npc.playerUsername} ============= touch ground GroundHit.point {NpcController.GroundHit.point}");
                    StateControllerMovement = EnumStateControllerMovement.FollowAgent;
                    TeleportAgentAIAndBody(IsTouchingGroundTimedCheck.GetGroundHit(NpcController.Npc.thisPlayerBody.position).point);
                    //PluginLoggerHook.LogDebug?.Invoke($"{NpcController.Npc.playerUsername} ============= NpcController.Npc.transform.position {NpcController.Npc.transform.position}");
                }
            }
            else if (Npc.isInElevator
                    && (StartOfRound.Instance.inShipPhase || !InternManager.Instance.IsShipReachable() || StartOfRound.Instance.shipIsLeaving)
                    && (NpcController.HasToMove || isProgressiveTeleporting))
            {
                NavigationGrid shipGrid = InternManager.Instance.RequestShipGrid(shipTransform: Npc.transform.parent,
                                                                                 cellSize: 0.5f,
                                                                                 agentRadius: agent.radius,
                                                                                 agentHeight: agent.height);
                internNavigator.Initialize(shipGrid);
                moveWithNavigator = true;
            }
            else if (InternManager.Instance.IsCurrentMoonCompanyMoon()
                    && StartOfRound.Instance.shipHasLanded
                    && (NpcController.HasToMove || isProgressiveTeleporting))
            {
                NavigationGrid companyMoonGrid = InternManager.Instance.RequestCompanyMoonGrid(cellSize: agent.radius,
                                                                                               agentRadius: agent.radius,
                                                                                               agentHeight: agent.height);
                internNavigator.Initialize(companyMoonGrid);
                moveWithNavigator = true;
            }

            if (moveWithNavigator)
            {
                MoveWithNavigator();
            }

            npcController.NearEntitiesPushVector = Vector3.zero;
        }

        private void MoveWithNavigator()
        {
            if (isProgressiveTeleporting)
            {
                if (!StartOfRound.Instance.inShipPhase &&
                    (!StartOfRound.Instance.shipHasLanded || StartOfRound.Instance.shipIsLeaving))
                {
                    FinishProgressiveTeleport();
                    return;
                }

                UpdateProgressiveTeleport();
                return;
            }

            if (!internNavigator.IsInsideGrid(Npc.transform.position))
            {
                if (internNavigator.TryGetClosestWalkableCell(Npc.transform.position, out Vector2Int closestCell))
                {
                    Vector3 target = internNavigator.CellToWorld(closestCell) + Npc.transform.up * 0.05f;
                    StartProgressiveTeleport(target);
                }
                return;
            }

            internNavigator.SetDestination(base.destination, Npc.transform.position);

            Vector3? direction = internNavigator.GetUpdatedDirection(Npc.transform.position, Npc.transform.up);

            if (internNavigator.ShouldTeleport)
            {
                StartProgressiveTeleport(internNavigator.TeleportPosition);
                return;
            }

            if (!direction.HasValue)
                return;

            // Move
            UpdateRandomMovementOffset();
            Vector3 movement = direction.Value * PluginRuntimeProvider.Context.Config.InternSpeed * speedMultiplierManualNavigator;
            movement += npcController.NearEntitiesPushVector;
            movement += randomMovementOffset;
            Npc.thisController.Move(movement * Time.deltaTime);

            // Rotation
            if (direction.Value.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction.Value, Vector3.up);
                float angle = Quaternion.Angle(Npc.transform.rotation, targetRotation);
                float rotationSpeed = Mathf.Lerp(
                    720f,  // min rot speed
                    1080f, // max rot speed
                    angle / 180f);

                Npc.transform.rotation = Quaternion.RotateTowards(
                    Npc.transform.rotation,
                    targetRotation,
                    rotationSpeed * Time.deltaTime);
            }
        }

        private readonly float speedMultiplierManualNavigator = 6f;
        private bool isProgressiveTeleporting;
        private Vector3 progressiveTeleportStart;
        private Vector3 progressiveTeleportTarget;
        private float progressiveTeleportElapsed;

        private const float ProgressiveTeleportDuration = 0.5f;

        private void UpdateProgressiveTeleport()
        {
            progressiveTeleportElapsed += Time.deltaTime;

            float t = Mathf.Clamp01(progressiveTeleportElapsed / ProgressiveTeleportDuration);

            Vector3 nextPosition = Vector3.Lerp(
                progressiveTeleportStart,
                progressiveTeleportTarget,
                t);

            Vector3 movement = nextPosition - Npc.transform.position;

            Npc.transform.position = nextPosition;
            Npc.ResetFallGravity();

            Vector3 direction = movement;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.001f)
            {
                Npc.transform.rotation = Quaternion.LookRotation(
                    direction,
                    Vector3.up);
            }

            if (t >= 1f)
                FinishProgressiveTeleport();
        }

        private void StartProgressiveTeleport(Vector3 target)
        {
            progressiveTeleportStart = Npc.transform.position;
            progressiveTeleportTarget = target;
            progressiveTeleportElapsed = 0f;

            isProgressiveTeleporting = true;
            Npc.thisController.enabled = false;
        }

        private void FinishProgressiveTeleport()
        {
            Npc.transform.position = progressiveTeleportTarget;
            Npc.thisController.enabled = true;
            Npc.ResetFallGravity();
            isProgressiveTeleporting = false;
        }

        private Vector3 randomMovementOffset;
        private float randomMovementTimer;
        private const float RandomMovementInterval = 1f;

        private void UpdateRandomMovementOffset()
        {
            randomMovementTimer += Time.deltaTime;

            if (randomMovementTimer < RandomMovementInterval)
                return;

            randomMovementTimer = 0f;

            randomMovementOffset = new Vector3(
                UnityEngine.Random.Range(-0.15f, 0.15f),
                0f,
                UnityEngine.Random.Range(-0.15f, 0.15f));
        }

        private bool ShouldFreeMovement()
        {
            if (IsTouchingGroundTimedCheck.IsTouchingGround(NpcController.Npc.thisPlayerBody.position))
            {
                string groundHitColliderName = IsTouchingGroundTimedCheck.GetGroundHitColliderName(NpcController.Npc.thisPlayerBody.position);
                if (!string.IsNullOrWhiteSpace(groundHitColliderName)
                    && dictComponentByCollider.TryGetValue(groundHitColliderName, out Component component))
                {
                    BridgeTrigger? bridgeTrigger = component as BridgeTrigger;
                    if (bridgeTrigger != null
                        && bridgeTrigger.fallenBridgeColliders.Length > 0
                        && bridgeTrigger.fallenBridgeColliders[0].enabled)
                    {
                        PluginLoggerHook.LogDebug?.Invoke($"{NpcController.Npc.playerUsername} on fallen bridge ! {groundHitColliderName}");
                        return true;
                    }
                }
            }

            if (NpcController.Npc.externalForces.y > 7.1f)
            {
                IsTouchingGroundTimedCheck.IsTouchingGround(NpcController.Npc.thisPlayerBody.position, forceCalculation: true);
                PluginLoggerHook.LogDebug?.Invoke($"{NpcController.Npc.playerUsername} externalForces.y {NpcController.Npc.externalForces.y} is touching ground {IsTouchingGroundTimedCheck.IsTouchingGround(NpcController.Npc.thisPlayerBody.position)}");
                return true;
            }

            return false;
        }

        public void FollowCrouchIfCanDo(bool panik = false)
        {
            if (panik
                && NpcController.Npc.isCrouching)
            {
                NpcController.OrderToToggleCrouch();
                return;
            }

            if (NpcController.GetSqrDistanceWithLocalPlayer() > InternManager.Instance.GetMaxDistanceCommand()
                && NpcController.Npc.isCrouching)
            {
                NpcController.OrderToToggleCrouch();
                return;
            }

            if (PluginRuntimeProvider.Context.Config.FollowCrouchWithPlayer
                && targetPlayer != null)
            {
                if (targetPlayer.isCrouching
                    && !NpcController.Npc.isCrouching)
                {
                    NpcController.OrderToToggleCrouch();
                }
                else if (!targetPlayer.isCrouching
                        && NpcController.Npc.isCrouching)
                {
                    NpcController.OrderToToggleCrouch();
                }
            }
        }

        public override void OnCollideWithPlayer(Collider other) // and interns
        {
            if (NpcController == null
                || NpcController.Npc == null
                || NpcController.Npc.isPlayerDead)
                return;

            if (other.CompareTag("Player"))
            {
                PlayerControllerB componentPlayer = other.GetComponent<PlayerControllerB>();
                if (componentPlayer != null)
                {
                    Vector3 push = (NpcController.Npc.transform.position - other.transform.position) * 100f;
                    push.y = 0f;
                    NpcController.NearEntitiesPushVector += push.normalized * 1.2f;
                }
            }
        }

        public override void OnCollideWithEnemy(Collider other, EnemyAI collidedEnemy)
        {
            if (!IsOwner)
            {
                return;
            }

            if (NpcController == null
                || NpcController.Npc == null
                || NpcController.Npc.isPlayerDead)
                return;

            if (collidedEnemy == null
                || collidedEnemy.GetType() == typeof(InternAI))
            {
                return;
            }

            if (collidedEnemy.GetType() == typeof(FlowerSnakeEnemy))
            {
                // FlowerSnakeEnemy collide with the intern collider
                collidedEnemy.OnCollideWithPlayer(InternBodyCollider);
                return;
            }

            if ((NpcController.Npc.transform.position - other.transform.position).sqrMagnitude < collidedEnemy.enemyType.pushPlayerDistance * collidedEnemy.enemyType.pushPlayerDistance)
            {
                NpcController.NearEntitiesPushVector += Vector3.Normalize((NpcController.Npc.transform.position - other.transform.position) * 100f) * collidedEnemy.enemyType.pushPlayerForce;
            }

            // Enemy collide with the intern collider
            collidedEnemy.OnCollideWithPlayer(InternBodyCollider);
        }

        public override void DetectNoise(Vector3 noisePosition, float noiseLoudness, int timesPlayedInOneSpot = 0, int noiseID = 0)
        {
            if (NpcController == null
                || NpcController.Npc == null
                || !NpcController.Npc.gameObject.activeSelf
                || !NpcController.Npc.isPlayerControlled
                || isEnemyDead
                || NpcController.Npc.isPlayerDead)
            {
                return;
            }

            // Player voice = 75 ?
            if (noiseID != 75)
            {
                return;
            }

            // Make the intern stop talking for some time
            InternIdentity.Voice.TryStopAudioFadeOut();

            if (IsOwner)
            {
                InternIdentity.Voice.SetNewRandomCooldownAudio();
            }

            PluginLoggerHook.LogDebug?.Invoke($"Intern {NpcController.Npc.playerUsername} detected noise noisePosition {noisePosition}, noiseLoudness {noiseLoudness}, timesPlayedInOneSpot {timesPlayedInOneSpot}, noiseID {noiseID}");

            // Player heard
            // todo : BT
        }

        public void SetAgent(bool enabled)
        {
            if (agent != null)
            {
                agent.enabled = enabled;
            }
        }

        //private float rimPower = 8f;
        //private float intensity = 3f;
        private void DebugChangeOutlineLive()
        {
            // Use this to see change in outline live and choose rimPower and intensity

            //if (PluginRuntimeProvider.Context.InputActionsInstance.MakeInternLookAtPosition.IsPressed())
            //{
            //    SimpleOutline.Remove(this.Npc.gameObject);
            //    rimPower += 0.1f;
            //    SimpleOutline.Add(this.Npc.gameObject,
            //                  StartOfRound.Instance.localPlayerController.gameplayCamera,
            //                  new Color(255 / 255f, 111 / 255f, 1 / 255f),
            //                  rimPower: rimPower,
            //                  intensity: intensity);
            //    PluginLoggerHook.LogDebug?.Invoke($"rimPower {rimPower}, intensity {intensity}");

            //}
            //if (PluginRuntimeProvider.Context.InputActionsInstance.ManageIntern.IsPressed())
            //{
            //    SimpleOutline.Remove(this.Npc.gameObject);
            //    rimPower -= 0.1f;
            //    SimpleOutline.Add(this.Npc.gameObject,
            //                  StartOfRound.Instance.localPlayerController.gameplayCamera,
            //                  new Color(255 / 255f, 111 / 255f, 1 / 255f),
            //                  rimPower: rimPower,
            //                  intensity: intensity);
            //    PluginLoggerHook.LogDebug?.Invoke($"rimPower {rimPower}, intensity {intensity}");
            //}
            //if (PluginRuntimeProvider.Context.InputActionsInstance.GrabIntern.IsPressed())
            //{
            //    SimpleOutline.Remove(this.Npc.gameObject);
            //    intensity += 0.1f;
            //    SimpleOutline.Add(this.Npc.gameObject,
            //                  StartOfRound.Instance.localPlayerController.gameplayCamera,
            //                  new Color(255 / 255f, 111 / 255f, 1 / 255f),
            //                  rimPower: rimPower,
            //                  intensity: intensity);
            //    PluginLoggerHook.LogDebug?.Invoke($"rimPower {rimPower}, intensity {intensity}");
            //}
            //if (PluginRuntimeProvider.Context.InputActionsInstance.ReleaseInterns.IsPressed())
            //{
            //    SimpleOutline.Remove(this.Npc.gameObject);
            //    intensity -= 0.1f;
            //    SimpleOutline.Add(this.Npc.gameObject,
            //                  StartOfRound.Instance.localPlayerController.gameplayCamera,
            //                  new Color(255 / 255f, 111 / 255f, 1 / 255f),
            //                  rimPower: rimPower,
            //                  intensity: intensity);
            //    PluginLoggerHook.LogDebug?.Invoke($"rimPower {rimPower}, intensity {intensity}");
            //}
        }
    }
}