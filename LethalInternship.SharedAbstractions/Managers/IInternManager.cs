using GameNetcodeStuff;
using LethalInternship.SharedAbstractions.Adapters;
using LethalInternship.SharedAbstractions.CommandsSystem;
using LethalInternship.SharedAbstractions.Enums;
using LethalInternship.SharedAbstractions.Interns;
using LethalInternship.SharedAbstractions.NetworkSerializers;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

namespace LethalInternship.SharedAbstractions.Managers
{
    public interface IInternManager
    {
        GameObject ManagerGameObject { get; }

        IInternAI[] AllInternAIs { get; }
        int IndexBeginOfInterns { get; }
        int AllEntitiesCount { get; }
        Vector3 ItemDropShipPos { get; set; }
        List<int> HeldInternsLocalPlayer { get; set; }
        bool IsServer { get; }
        Dictionary<EnemyAI, INoiseListener> DictEnemyAINoiseListeners { get; }
        List<IBodyReplacementBase> ListBodyReplacementOnDeadBodies { get; set; }
        Transform? ShipTransform { get; }
        VehicleController? VehicleController { get; }

        void Init();
        void DestroyMonoManagers();
        IInternAI? GetInternAI(int playerClientId);
        IInternAI? GetInternAIByInternId(int internId);
        void ManagePoolOfInterns();
        void SyncEndOfRoundInterns();
        void UpdateSoundManagerWithInterns(int irlPlayersAndInternsCount);

        bool IsPlayerIntern(PlayerControllerB player);
        bool IsIdPlayerIntern(int id);
        bool IsIdPlayerInternOwnerLocal(int idPlayer);
        bool AreInternsScheduledToLand();
        bool IsPlayerLocalOrInternOwnerLocal(PlayerControllerB player);
        bool IsColliderFromLocalOrInternOwnerLocal(Collider collider);
        bool IsPlayerInternOwnerLocal(PlayerControllerB player);
        bool IsPlayerInternControlledAndOwner(PlayerControllerB player);
        bool IsAnInternAiOwnerOfObject(GrabbableObject grabbableObject);

        int GetDamageFromSlimeIfIntern(PlayerControllerB player);
        IInternAI? GetInternAIIfLocalIsOwner(int index);
        void GetAliveAndSpawnInternsAI(List<IInternAI> result);
        List<IInternAI> GetInternsAIOwnedByLocal();
        void GetAliveAndSpawnInternsAIOwnedByLocal(List<IInternAI> result);
        IInternAI? GetInternAiOwnerOfObject(GrabbableObject grabbableObject);
        List<IInternAI> GetInternsAiHoldByPlayer(int idPlayerHolder);
        IInternIdentity? GetIdentityAssociatedWithBody(PlayerControllerB body);

        void ExecuteOrder(Order order);
        int GetMaxDistanceCommand();
        void GlobalCommandServerRpc(EnumInputAction enumInputAction);

        void SyncLoadedJsonIdentitiesServerRpc(ulong clientId);
        void SetInternsInElevatorLateUpdate(float deltaTime);
        void UpdateAllInternsVoiceEffects();
        void ResetIdentities();
        void SpawnInternsFromDropShip(Transform[] spawnPositions);
        void TeleportOutInterns(ShipTeleporter teleporter, Random shipTeleporterSeed);
        void VehicleHasLanded();
        void SpawnThisIdentityServerRpc(int identityID, SpawnInternsParamsNetworkSerializable spawnInternsParamsNetworkSerializable);
        void SpawnThisIdentityThisBodyServerRpc(int identityID,
                                                int bodyID,
                                                SpawnInternsParamsNetworkSerializable spawnInternsParamsNetworkSerializable);
        void SyncGroupCreditsForNotOwnerTerminalServerRpc(int newGroupCredits, int numItemsInShip);
        void UpdateReviveCountServerRpc(int id);
        IInternCullingBodyInfo? GetInternCullingBodyInfo(GameObject gameObject);
        void HideShowRagdollModel(PlayerControllerB internController, bool show);
        void UpdateReviveCompanyRemainingRevivesServerRpc(string identityName);
        int MaxHealthPercent(int percentage, int maxHealth);
        bool DidAnInternJustTalkedClose(int idInternTryingToTalk);
        void PlayAudibleNoiseForIntern(int internID,
                                       Vector3 noisePosition,
                                       float noiseRange = 10f,
                                       float noiseLoudness = 0.5f,
                                       int noiseID = 0);
        void HideShowInternControllerModel(GameObject internObject, bool show);

        // Shovel
        bool ShouldShovelIgnoreIntern(Shovel shovel, Transform transform);

        /// <summary>
        /// Check all object array
        /// </summary>
        /// <returns><c>GrabbableObject</c>GrabbableObject to try to grab</returns>
        List<GrabbableObject> LookingForItemsToGrabInMap(List<GrabbableObject> items, bool forcePickUp = false);
        /// <summary>
        /// Check all conditions for deciding if an item is grabbable or not.
        /// </summary>
        /// <param name="grabbableObject">Item to check</param>
        /// <returns></returns>
        bool IsGrabbableObjectGrabbable(GrabbableObject grabbableObject, bool forcePickUp = false);
        bool IsGrabbableObjectBlackListed(GameObject gameObjectToEvaluate);

        bool IsItemUsableWeapon(GrabbableObject grabbableObject);

        bool IsItemUsableItem(GrabbableObject grabbableObject);

        List<EnemyAI> GetEnemiesList();
        bool IsEnemyKillable(EnemyAI enemy);

        bool ShouldIgnoreInternsEndScreen(PlayerControllerB player);

        void GetListOfAvailableSuitIDs(List<int> indexesSpawnedSuits);

        DepositItemsDesk? GetDepositItemsDesk();

        bool CanSellInCurrentMoon();
        bool IsCurrentMoonCompanyMoon();
        bool IsShipReachable();
        void SetInternGrabbedByWithNewRagdollObjectServerRpc(int idInternController,
                                                             int idPlayerHolder);

        bool IsRagdollBodyRegistred(RagdollGrabbableObject rgo);
    }
}
