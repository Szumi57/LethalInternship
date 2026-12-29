using GameNetcodeStuff;
using LethalInternship.SharedAbstractions.Adapters;
using LethalInternship.SharedAbstractions.CommandsSystem;
using LethalInternship.SharedAbstractions.Enums;
using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace LethalInternship.SharedAbstractions.Interns
{
    public interface IInternAI
    {
        int InternId { get; }
        INpcController NpcController { get; }
        PlayerControllerB Npc { get; }
        IInternIdentity InternIdentity { get; set; }
        IRagdollInternBody RagdollInternBody { get; set; }
        bool AnimationCoroutineRagdollingRunning { get; }
        List<IBodyReplacementBase> ListModelReplacement { get; }

        GameObject GameObject { get; }
        ulong OwnerClientId { get; }
        bool IsOwner { get; }
        NetworkObject NetworkObject { get; }
        Transform Transform { get; }

        bool IsSpawned { get; }
        bool IsEnemyDead { get; }

        EnumCommandTypes PendingCommand { get; }
        EnumCommandTypes CurrentCommand { get; }
        IPointOfInterest? GetPointOfInterest();
        void AssignOrder(Order order);
        void SetFallbackCommand(bool playVoice = true);
        void SetCommandToFollowPlayer(bool playVoice = true);
        void SetCommandToScavenging(EnumCommandTypes scavengingTo);
        void SetCommandToFetchItem(GrabbableObject itemToFetch);
        void SetCommandTo(IPointOfInterest pointOfInterest, bool playVoice = true);
        void SetCommandToAttackEnemy(EnemyAI enemy);
        void SetCommandToDropToShip();
        void SetCommandToDropToGatheringPoint();
        void SetCommandToDropToCruiser();
        void SetCommandToUnloadFromCruiser();
        void SetCommandToUnloadFromGatheringPoint();
        void SetCommandToWaitForCommand(bool wait);

        void SetCommandToSellItemsInCruiser();
        void SetCommandToSellItemsInShip();
        //void SetCommandToSellItemsOnGatheringPoint();
        void SetCommandToSellItemsOnMap();
        void SetCommandToSellItemsInHands();

        EnumTempCommandFeedback TempCommandFeedback { get; }
        void SetCommandFeedback(EnumTempCommandFeedback commandFeedback);
        void OnCollisionWithCruiser();

        void AdaptController(PlayerControllerB playerControllerB);
        void UpdateController();

        void SyncJump();
        void SyncLandFromJump(bool fallHard);

        GrabbableObject? ChooseFirstPickedUpItem(EnumOptionsGetItems options);
        GrabbableObject? ChooseLastPickedUpItem(EnumOptionsGetItems options);
        void DropItem(GrabbableObject itemToDrop,
                      bool placeObject = false,
                      NetworkObject parentObjectTo = null!,
                      Vector3 placePosition = default(Vector3));
        void DropTwoHandItem();
        void DropAllItems(EnumOptionsGetItems dropOptions,
                          bool waitBetweenItems = true,
                          bool placeObject = false,
                          NetworkObject parentObjectTo = null!,
                          Vector3 placePosition = default(Vector3));
        void DropAllItemsOnCounter(EnumOptionsGetItems dropOptions,
                                          DepositItemsDesk depositItemsDesk,
                                          bool waitBetweenItems = true);
        void StopSinkingState();

        Action<IInternAI>? OnInternDead { get; set; }
        void SyncDamageIntern(int damageNumber,
                              CauseOfDeath causeOfDeath = CauseOfDeath.Unknown,
                              int deathAnimation = 0,
                              bool fallDamage = false,
                              Vector3 force = default);
        void DamageInternFromOtherClientServerRpc(int damageAmount, Vector3 hitDirection, int playerWhoHit);
        void SyncKillIntern(Vector3 bodyVelocity,
                            bool spawnBody = true,
                            CauseOfDeath causeOfDeath = CauseOfDeath.Unknown,
                            int deathAnimation = 0,
                            Vector3 positionOffset = default);
        void UpdateInternSpecialAnimationValue(bool specialAnimation, float timed, bool climbingLadder);
        void SyncDeadBodyPositionServerRpc(Vector3 newBodyPosition);
        void StartPerformingEmoteInternServerRpc(int emoteID);
        void TeleportIntern(Vector3 pos, bool? setOutside = null, bool isUsingEntrance = false);
        bool IsSpawningAnimationRunning();
        bool AreHandsFree();
        bool AreFreeSlotsAvailable();
        bool CanHoldItem(GrabbableObject grabbableObject);
        bool IsHoldingItem(GrabbableObject grabbableObject);
        void UpdateItemOffsetsWhileHeld();
        bool IsHoldingTwoHandedItem();
        void UpdateItemRotation(GrabbableObject grabbableObject);
        void BeginSwapWeaponWith(GrabbableObject newWeapon);
        void UseItem(GrabbableObject item);

        bool IsClientOwnerOfIntern();
        void SyncStopPerformingEmote();
        void SyncChangeSinkingState(bool startSinking, float sinkingSpeed = 0f, int audioClipIndex = 0);
        void SyncDisableJetpackMode();
        void UpdateInternAnimationServerRpc(int animationState, float animationSpeed);
        void SyncUpdateInternRotationAndLook(string stateIndicator, Vector3 direction, int intEnumObjectsLookingAt, Vector3 playerEyeToLookAt, Vector3 positionToLookAt);
        void SyncUpdateInternPosition(Vector3 newPos,
                                      Vector3 meshPos,
                                      bool inElevator,
                                      bool inShipRoom,
                                      bool exhausted,
                                      bool isPlayerGrounded);
        void SyncSetFaceUnderwaterServerRpc(bool isUnderwater);
        string GetSizedBillboardStateIndicator();
        void HealthRegen();
        void PerformTooManyEmoteInternServerRpc(int tooManyEmoteID);
        void StopPerformTooManyEmoteInternServerRpc();
        void HideShowLevelStickerBetaBadge(bool show);
        void ChangeSuitInternServerRpc(ulong idInternController, int suitID);
        void SyncReleaseIntern(PlayerControllerB playerGrabberController);

        Action<IInternAI>? OnOwnerChanged { get; set; }
        void SyncAssignTargetAndSetMovingTo(PlayerControllerB newTarget);
        void GrabInternServerRpc(ulong idPlayerGrabberController);
        void GrabInternLocal(ulong idPlayerGrabberController);

        Action<IInternAI>? OnHeldItemsChanged { get; set; }
        List<GrabbableObject> GetHeldGrabbableObjects();
        GrabbableObject? GetHeldWeapon();
        GrabbableObject? GetCurrentlyHeldItem();
        int GetNbHeldItems();
        void GrabItemServerRpc(NetworkObjectReference networkObjectReference);
        void GrabItem(GrabbableObject grabbableObject);
        void GiveItemToInternServerRpc(ulong playerClientIdGiver, NetworkObjectReference networkObjectReference);
        void PlayAudioServerRpc(string clipName, int enumTalkativeness);
        void HitTargetWithShovel(Shovel shovel);
        void HitTargetWithKnife(KnifeItem knife);

        void SetAutoDefenseModeServerRpc(bool autoDefense);

        // Npc adapter
        Vector3 GetBillBoardPosition(GameObject bodyModel);

        float GetAngleFOVWithLocalPlayer(Transform localPlayerCameraTransform, Vector3 internBodyPos);

        float GetClosestPlayerDistance();

        // GiantKiwi
        void SyncWatchingThreatGiantKiwiServerRpc(NetworkObjectReference giantKiwiNOR);
        void SyncAttackingThreatGiantKiwiServerRpc(NetworkObjectReference giantKiwiNOR);

        // RadMech
        void SyncSetTargetToThreatServerRpc(NetworkObjectReference radMechNOR, Vector3 lastSeenPos);
        // Turret
        void SetTurretDanger(Turret turret);
        bool IsTalking();
    }
}