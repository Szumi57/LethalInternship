using LethalInternship.Core.Interns.AI;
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
