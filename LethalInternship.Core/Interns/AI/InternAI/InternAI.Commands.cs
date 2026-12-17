using LethalInternship.Core.Interns.AI.BT;
using LethalInternship.Core.Managers;
using LethalInternship.SharedAbstractions.CommandsSystem;
using LethalInternship.SharedAbstractions.Enums;
using LethalInternship.SharedAbstractions.Hooks.PluginLoggerHooks;
using LethalInternship.SharedAbstractions.Interns;
using Unity.Netcode;
using UnityEngine;

namespace LethalInternship.Core.Interns.AI
{
    public partial class InternAI
    {
        public BTController BTController = null!;

        public IPointOfInterest? PointOfInterest = null!;
        public EnumCommandTypes CurrentCommand { get; private set; }
        public EnumCommandTypes PendingCommand { get; private set; }
        public EnumTempCommandFeedback TempCommandFeedback { get; private set; }

        private EnumVoicesState voiceToPlay;

        private float tempCommandFeedbackTimer;

        #region Commands

        public IPointOfInterest? GetPointOfInterest()
        {
            if (InternManager.Instance.CheckAndClearInvalidPointOfInterest(this.PointOfInterest))
            {
                this.PointOfInterest = null;
                return null;
            }

            return this.PointOfInterest;
        }

        public void AssignOrder(Order order)
        {
            order.ApplyTo(this);
        }

        public void SetCommandTo(IPointOfInterest pointOfInterest, bool playVoice = true)
        {
            this.PointOfInterest = pointOfInterest;

            EnumCommandTypes? newCommand = pointOfInterest.GetCommand();
            if (newCommand == null)
            {
                SetFallbackCommand();
                return;
            }

            SetCommand(newCommand.Value, playVoice ? EnumVoicesState.OrderedToGoThere : EnumVoicesState.None);
            BTController.BTContext.ResetTriedDoors();
            BTController.BTContext.SetDestination(position: pointOfInterest.GetPoint());

            // AI
            BTController.ResetContextNewCommandToInterestPoint(pointOfInterest);
        }

        public void SetFallbackCommand(bool playVoice = true)
        {
            if (StartOfRound.Instance.inShipPhase
                || InternManager.Instance.CanSellInCurrentMoon())
            {
                Transform? shipTransform = InternManager.Instance.ShipTransform;
                if (shipTransform == null)
                {
                    PluginLoggerHook.LogError?.Invoke("InputManager GiveOrderGoToShip shipTransform not found !");
                    SetCommandToFollowPlayer();
                    return;
                }

                IPointOfInterest pointOfInterest = InternManager.Instance.GetPointOfInterestOrNewShipPoint(shipTransform);
                SetCommandTo(pointOfInterest);
                BTController.BTContext.SetDestination(position: pointOfInterest.GetPoint());
            }
            else
            {
                SetCommandToFollowPlayer();
            }
        }

        public void SetCommandToFollowPlayer(bool playVoice = true)
        {
            if (this.targetPlayer == null)
            {
                PluginLoggerHook.LogWarning?.Invoke($"{Npc.playerUsername} no target player assigned, wait for someone to manage this intern before giving commands.");
                return;
            }

            //Debug.Log($"{Npc.playerUsername} SetCommandToFollowPlayer {Environment.StackTrace}");
            SetCommand(EnumCommandTypes.FollowPlayer, playVoice ? EnumVoicesState.OrderedToFollow : EnumVoicesState.None);
            this.PointOfInterest = null;

            // AI
            BTController.BTContext.SetDestination(transform: this.targetPlayer.transform);
            //BTController.ResetContextNewCommandFollowPlayer();
        }

        public void SetCommandToScavenging(EnumCommandTypes scavengingTo)
        {
            SetCommand(scavengingTo, EnumVoicesState.NowScavenging);
            this.PointOfInterest = null;
            BTController.BTContext.ResetCheckedLists();
            BTController.BTContext.ResetTargetItem();
        }
        public void SetCommandToScavengingToShip()
        {
            SetCommand(EnumCommandTypes.ScavengingToShip, EnumVoicesState.NowScavenging);
            this.PointOfInterest = null;

            // AI
            BTController.ResetContextNewCommandToScavenging();
        }
        public void SetCommandToScavengingToCruiser()
        {
            SetCommand(EnumCommandTypes.ScavengingToCruiser, EnumVoicesState.NowScavenging);
            this.PointOfInterest = null;

            // AI
            BTController.ResetContextNewCommandToScavenging();
        }
        public void SetCommandToScavengingToGatheringPoint()
        {
            SetCommand(EnumCommandTypes.ScavengingToGatheringPoint, EnumVoicesState.NowScavenging);
            this.PointOfInterest = null;

            // AI
            BTController.ResetContextNewCommandToScavenging();
        }

        public void SetCommandToFetchItem(GrabbableObject itemToFetch)
        {
            this.PointOfInterest = null;

            // AI
            if (BTController.BTContext.HasTriedItem(itemToFetch))
            {
                Debug.Log($"x {Npc.playerUsername} SetCommandToFetchItem HasTriedItem {itemToFetch.itemProperties.itemName}");
                SetCommandFeedback(EnumTempCommandFeedback.NoPath);
                SetFallbackCommand();
            }
            else
            {
                SetCommand(EnumCommandTypes.GoFetchItem, EnumVoicesState.OrderedToGoThere);
                BTController.BTContext.SetDestination(item: itemToFetch);
                BTController.ResetContextNewCommandGoFetchItem(itemToFetch);
            }
        }

        public void SetCommandToAttackEnemy(EnemyAI enemy)
        {
            SetCommand(EnumCommandTypes.Kill, EnumVoicesState.None);
            this.PointOfInterest = null;
            BTController.BTContext.SetDestination(enemyAI: enemy);

            // AI
            BTController.ResetContextAttackEnemy(enemy);
        }

        public void SetCommandToDropToShip()
        {
            Transform? shipTransform = InternManager.Instance.ShipTransform;
            if (shipTransform == null)
            {
                PluginLoggerHook.LogError?.Invoke($"{Npc.playerUsername} SetCommandToDropToShip shipTransform not found !");
                SetCommandFeedback(EnumTempCommandFeedback.NoShip);
                SetFallbackCommand(playVoice: false);
                return;
            }
            if (this.AreHandsFree())
            {
                PluginLoggerHook.LogDebug?.Invoke($"{Npc.playerUsername} SetCommandToDropToShip but no items held = SetFallbackCommand");
                SetCommandFeedback(EnumTempCommandFeedback.NotHoldingItems);
                SetFallbackCommand(playVoice: false);
                return;
            }

            // SetCommand DropAllItemsToShip
            SetCommand(EnumCommandTypes.DropAllItemsToShip, EnumVoicesState.NowScavenging);
            this.PointOfInterest = null;
            IPointOfInterest pointOfInterest = InternManager.Instance.GetPointOfInterestOrNewShipPoint(shipTransform);
            BTController.BTContext.SetDestination(transform: shipTransform);

            // AI
            BTController.ResetContextNewCommandDropToPos(pointOfInterest);
        }
        public void SetCommandToDropToGatheringPoint()
        {
            if (InternManager.Instance.GatheringPoint == null)
            {
                PluginLoggerHook.LogError?.Invoke($"{Npc.playerUsername} SetCommandToDropToGatheringPoint no gathering point set !");
                SetCommandFeedback(EnumTempCommandFeedback.NoGatheringPoint);
                SetFallbackCommand(playVoice: false);
                return;
            }
            if (this.AreHandsFree())
            {
                PluginLoggerHook.LogDebug?.Invoke($"{Npc.playerUsername} SetCommandToDropToGatheringPoint but no items held = SetFallbackCommand");
                SetCommandFeedback(EnumTempCommandFeedback.NotHoldingItems);
                SetFallbackCommand(playVoice: false);
                return;
            }

            // SetCommand DropAllItemsOnGatheringPoint
            SetCommand(EnumCommandTypes.DropAllItemsOnGatheringPoint, EnumVoicesState.NowScavenging);
            this.PointOfInterest = null;
            BTController.BTContext.SetDestination(position: InternManager.Instance.GatheringPoint.GetPoint());

            // AI
            BTController.ResetContextNewCommandDropToPos(InternManager.Instance.GatheringPoint);
        }
        public void SetCommandToDropToCruiser()
        {
            if (InternManager.Instance.VehicleController == null)
            {
                PluginLoggerHook.LogError?.Invoke($"{Npc.playerUsername} SetCommandToDropToCruiser no cruiser !");
                SetCommandFeedback(EnumTempCommandFeedback.NoVehicle);
                SetFallbackCommand(playVoice: false);
                return;
            }
            if (this.AreHandsFree())
            {
                PluginLoggerHook.LogDebug?.Invoke($"{Npc.playerUsername} SetCommandToDropToCruiser but no items held = SetFallbackCommand");
                SetCommandFeedback(EnumTempCommandFeedback.NotHoldingItems);
                SetFallbackCommand(playVoice: false);
                return;
            }

            SetCommand(EnumCommandTypes.DropAllItemsInCruiser, EnumVoicesState.NowScavenging);
            this.PointOfInterest = null;
            BTController.BTContext.SetDestination(transform: InternManager.Instance.VehicleController.transform);

            // AI
            BTController.ResetContextNewCommandDropToCruiser();
        }

        public void SetCommandToUnloadFromCruiser()
        {
            if (InternManager.Instance.VehicleController == null)
            {
                PluginLoggerHook.LogError?.Invoke($"{Npc.playerUsername} SetCommandToUnloadFromCruiser no cruiser !");
                SetCommandFeedback(EnumTempCommandFeedback.NoVehicle);
                SetFallbackCommand(playVoice: false);
                return;
            }

            SetCommand(EnumCommandTypes.UnloadCruiser, EnumVoicesState.NowScavenging);
            this.PointOfInterest = null;

            // AI
            BTController.ResetContextNewCommandUnloadFromCruiser();
        }
        public void SetCommandToUnloadFromGatheringPoint()
        {
            if (InternManager.Instance.GatheringPoint == null)
            {
                PluginLoggerHook.LogError?.Invoke($"{Npc.playerUsername} SetCommandToUnloadFromGatheringPoint no gathering point set !");
                SetCommandFeedback(EnumTempCommandFeedback.NoGatheringPoint);
                SetFallbackCommand(playVoice: false);
                return;
            }

            SetCommand(EnumCommandTypes.UnloadGatheringPoint, EnumVoicesState.NowScavenging);
            this.PointOfInterest = null;

            // AI
            BTController.ResetContextNewCommandUnloadFromPos(InternManager.Instance.GatheringPoint);
        }

        public void SetCommandToSellItemsInCruiser()
        {
            if (InternManager.Instance.VehicleController == null)
            {
                PluginLoggerHook.LogError?.Invoke($"{Npc.playerUsername} SetCommandToSellItemsInCruiser no cruiser !");
                SetCommandFeedback(EnumTempCommandFeedback.NoVehicle);
                SetFallbackCommand(playVoice: false);
                return;
            }

            SetCommand(EnumCommandTypes.SellItemsInCruiser, EnumVoicesState.NowScavenging);
            this.PointOfInterest = null;
        }
        public void SetCommandToSellItemsInShip()
        {
            SetCommand(EnumCommandTypes.SellItemsInShip, EnumVoicesState.NowScavenging);
            this.PointOfInterest = null;
        }
        //public void SetCommandToSellItemsOnGatheringPoint()
        //{
        //    SetCommand(EnumCommandTypes.SellItemsOnGatheringPoint, EnumVoicesState.NowScavenging);
        //    this.PointOfInterest = null;
        //}
        public void SetCommandToSellItemsOnMap()
        {
            SetCommand(EnumCommandTypes.SellItemsOnMap, EnumVoicesState.NowScavenging);
            this.PointOfInterest = null;
        }
        public void SetCommandToSellItemsInHands()
        {
            SetCommand(EnumCommandTypes.SellItemsInHands, EnumVoicesState.NowScavenging);
            this.PointOfInterest = null;
        }

        private void SetCommand(EnumCommandTypes command, EnumVoicesState voiceCommand)
        {
            if (CurrentCommand == EnumCommandTypes.WaitForCommand)
            {
                PluginLoggerHook.LogDebug?.Invoke($"{Npc.playerUsername} SetPendingCommand {command}");
                PendingCommand = command;
                voiceToPlay = voiceCommand;
            }
            else
            {
                PluginLoggerHook.LogDebug?.Invoke($"{Npc.playerUsername} SetCurrentCommand {command}");
                CurrentCommand = command;
                PlayVoiceAfterCommand(voiceCommand);

                internIdentity?.OnCommandChanged?.Invoke(internIdentity);
            }
        }

        public void SetCommandToWaitForCommand(bool wait)
        {
            if (wait)
            {
                PendingCommand = CurrentCommand;
                CurrentCommand = EnumCommandTypes.WaitForCommand;
                //Debug.Log($"SetCommandToWaitForCommand wait true");
            }
            else
            {
                if (CurrentCommand == EnumCommandTypes.WaitForCommand)
                {
                    CurrentCommand = PendingCommand;
                    if (CurrentCommand == EnumCommandTypes.WaitForCommand
                        || CurrentCommand == EnumCommandTypes.None)
                    {
                        SetFallbackCommand(playVoice: false);
                        CurrentCommand = PendingCommand;
                        //Debug.Log($"SetCommandToWaitForCommand wait false, new command {CurrentCommand}");
                    }

                    // Voice
                    PlayVoiceAfterCommand(voiceToPlay);

                    internIdentity?.OnCommandChanged?.Invoke(internIdentity);
                }
            }
        }

        private void PlayVoiceAfterCommand(EnumVoicesState voice)
        {
            if (voice != EnumVoicesState.None)
            {
                TryPlayCurrentOrderVoiceAudio(voiceToPlay);
            }
        }

        #endregion

        private void CheckTempCommandFeedbackTimer()
        {
            tempCommandFeedbackTimer += Time.deltaTime;
            if (tempCommandFeedbackTimer > 3f)
            {
                tempCommandFeedbackTimer = 0f;
                TempCommandFeedback = EnumTempCommandFeedback.None;
            }
        }

        public void SetCommandFeedback(EnumTempCommandFeedback commandFeedback)
        {
            TempCommandFeedback = commandFeedback;
            tempCommandFeedbackTimer = 0f;
        }

        public void HitTargetWithShovel(Shovel shovel)
        {
            EnemyAI? enemyAI = BTController.GetTarget();
            if (enemyAI == null)
            {
                PluginLoggerHook.LogWarning?.Invoke($"HitTargetWithShovel, no target found");
                return;
            }

            enemyAI.HitEnemyOnLocalClient(force: shovel.shovelHitForce,
                                          hitDirection: this.Npc.gameplayCamera.transform.forward,
                                          playerWhoHit: this.Npc,
                                          playHitSFX: true,
                                          hitID: 1);

            RoundManager.PlayRandomClip(shovel.shovelAudio, shovel.hitSFX, true, 1f, 0, 1000);
            RoundManager.Instance.PlayAudibleNoise(base.transform.position, 17f, 0.8f, 0, false, 0);
            this.Npc.playerBodyAnimator.SetTrigger("shovelHit");
            shovel.HitShovelServerRpc(-1);
        }

        public void HitTargetWithKnife(KnifeItem knife)
        {
            EnemyAI? enemyAI = BTController.GetTarget();
            if (enemyAI == null)
            {
                PluginLoggerHook.LogWarning?.Invoke($"HitTargetWithKnife, no target found");
                return;
            }

            enemyAI.HitEnemyOnLocalClient(force: knife.knifeHitForce,
                                          hitDirection: this.Npc.gameplayCamera.transform.forward,
                                          playerWhoHit: this.Npc,
                                          playHitSFX: true,
                                          hitID: 1);

            RoundManager.PlayRandomClip(knife.knifeAudio, knife.hitSFX, true, 1f, 0, 1000);
            RoundManager.Instance.PlayAudibleNoise(base.transform.position, 17f, 0.8f, 0, false, 0);
            knife.HitShovelServerRpc(-1);
        }

        [ServerRpc(RequireOwnership = false)]
        public void SetAutoDefenseModeServerRpc(bool autoDefense)
        {
            SetAutoDefenseModeClientRpc(autoDefense);
        }

        [ClientRpc]
        private void SetAutoDefenseModeClientRpc(bool autoDefense)
        {
            this.InternIdentity.SetAutoDefense(autoDefense);
        }

        public void OnCollisionWithCruiser()
        {
            this.BTController.ResetContext();

            VehicleController? vehicleController = InternManager.Instance.VehicleController;
            if (vehicleController == null)
                return;

            if (this.npcController.IsControllerInCruiser)
                return;

            if (this.CurrentCommand == EnumCommandTypes.GoToVehicle)
            {
                this.EnterCruiser(vehicleController);
                return;
            }

            if (this.CurrentCommand == EnumCommandTypes.ScavengingToCruiser
                && !this.AreFreeSlotsAvailable())
            {
                this.EnterCruiser(vehicleController);
                return;
            }

            if (this.CurrentCommand == EnumCommandTypes.UnloadCruiser
                && this.BTController.GetTargetItem() != null)
            {
                this.EnterCruiser(vehicleController);
                return;
            }

            if (this.CurrentCommand == EnumCommandTypes.DropAllItemsInCruiser)
            {
                this.EnterCruiser(vehicleController);
                return;
            }
        }
    }
}
