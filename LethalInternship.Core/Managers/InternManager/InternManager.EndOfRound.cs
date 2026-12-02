using LethalInternship.Core.Interns.AI;
using LethalInternship.SharedAbstractions.Enums;
using LethalInternship.SharedAbstractions.Interns;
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
        }

        private void EndOfRoundForInterns()
        {
            DictEnemyAINoiseListeners.Clear();
            ListEnemyAINonNoiseListeners.Clear();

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

                IInternIdentity? internIdentity = GetIdentityAssociatedWithBody(internAI.Npc);
                if (internIdentity != null) internIdentity.Status = EnumStatusIdentity.InShip;

                // Teleport intern
                internAI.TeleportIntern(this.GetRandomShipSpawnPosition());
            }
        }

        #endregion
    }
}
