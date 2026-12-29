using GameNetcodeStuff;
using LethalInternship.Core.Interns.AI;
using LethalInternship.SharedAbstractions.Interns;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

namespace LethalInternship.Core.Managers
{
    public partial class InternManager
    {
        #region SyncEndOfRoundInterns

        /// <summary>
        /// Only for the owner of <c>InternManager</c>, call server and clients to count intern left alive to re-drop on next round
        /// </summary>
        public void SyncEndOfRoundInterns()
        {
            if (!base.IsOwner)
            {
                return;
            }

            if (base.IsServer)
            {
                SyncEndOfRoundInternsFromServerToClientRpc();
            }
        }

        /// <summary>
        /// Client side, count intern left alive to re-drop on next round
        /// </summary>
        [ClientRpc]
        private void SyncEndOfRoundInternsFromServerToClientRpc()
        {
            EndOfRoundForInterns();

            // Remove gathering point
            SetGatheringPoint(point: null);
        }

        private void EndOfRoundForInterns()
        {
            DictEnemyAINoiseListeners.Clear();
            ListEnemyAINonNoiseListeners.Clear();
            PlayerControllerB localPlayer = StartOfRound.Instance.localPlayerController;
            List<IInternAI> internsAIsHoldByPlayer = new List<IInternAI>();

            if (!localPlayer.isPlayerDead
                && localPlayer.isInHangarShipRoom)
            {
                internsAIsHoldByPlayer = GetInternsAiHoldByPlayer((int)localPlayer.playerClientId);
                for (int i = 0; i < internsAIsHoldByPlayer.Count; i++)
                {
                    internsAIsHoldByPlayer[i].SyncReleaseIntern(localPlayer);
                }
            }

            int index = 0;
            foreach (InternAI internAI in AllInternAIs)
            {
                if (internAI == null
                    || internAI.isEnemyDead
                    || internAI.NpcController.Npc.isPlayerDead
                    || !internAI.NpcController.Npc.isPlayerControlled)
                {
                    continue;
                }

                if (internsAIsHoldByPlayer.Contains(internAI)) // releasing interns
                {
                    continue;
                }

                if (!internAI.Npc.isInElevator)
                {
                    internAI.SyncKillIntern(Vector3.zero);
                    continue;
                }

                if (!internAI.Npc.isInHangarShipRoom)
                {
                    // Teleport intern
                    internAI.TeleportIntern(this.GetShipSpawnPosition(index++));
                }
            }
        }

        #endregion
    }
}
