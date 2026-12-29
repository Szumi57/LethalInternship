using LethalInternship.Core.Interns;
using LethalInternship.SharedAbstractions.Constants;
using LethalInternship.SharedAbstractions.Enums;
using LethalInternship.SharedAbstractions.Hooks.PluginLoggerHooks;
using LethalInternship.SharedAbstractions.Interns;
using LethalInternship.SharedAbstractions.ManagerProviders;
using LethalInternship.SharedAbstractions.Managers;
using LethalInternship.SharedAbstractions.NetworkSerializers;
using LethalInternship.SharedAbstractions.PluginRuntimeProvider;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

namespace LethalInternship.Core.Managers
{
    public class IdentityManager : MonoBehaviour, IIdentityManager
    {
        private static IdentityManager _instance = null!;
        public static IdentityManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    var go = new GameObject(nameof(IdentityManager));
                    _instance = go.AddComponent<IdentityManager>();
                    DontDestroyOnLoad(go);
                }
                return _instance;
            }
        }

        public IInternIdentity[] InternIdentities = null!;

        private ConfigIdentity[] configIdentities = null!;

        private readonly List<IInternIdentity> _queryBuffer = new List<IInternIdentity>();

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            IdentityManagerProvider.Register(this);

            // Identities
            InitIdentities(PluginRuntimeProvider.Context.Config.ConfigIdentities.configIdentities);
        }

        private void Update()
        {
            if (InternIdentities == null)
            {
                return;
            }

            IInternIdentity internIdentity;
            for (int i = 0; i < InternIdentities.Length; i++)
            {
                internIdentity = InternIdentities[i];
                if (internIdentity != null
                    && internIdentity.Voice != null)
                {
                    internIdentity.Voice.CountTime(Time.deltaTime);
                }
            }
        }

        private void OnDestroy()
        {
            IdentityManagerProvider.Unregister(this);
        }

        public void InitIdentities(ConfigIdentity[] configIdentities)
        {
            PluginLoggerHook.LogDebug?.Invoke($"InitIdentities... nbIdentities {configIdentities.Length}");
            InternIdentities = new InternIdentity[configIdentities.Length];
            this.configIdentities = configIdentities;

            // InitNewIdentity
            for (int i = 0; i < configIdentities.Length; i++)
            {
                InternIdentities[i] = InitNewIdentity(i);
            }
        }

        private InternIdentity InitNewIdentity(int idIdentity)
        {
            // Get a config identity
            string name;
            ConfigIdentity configIdentity;
            if (idIdentity >= this.configIdentities.Length)
            {
                configIdentity = ConfigConst.DEFAULT_CONFIG_IDENTITY;
                name = string.Format(configIdentity.name, idIdentity);
                configIdentity.voicePitch = UnityEngine.Random.Range(0.8f, 1.2f);
            }
            else
            {
                configIdentity = this.configIdentities[idIdentity];
                name = configIdentity.name;
            }

            // Suit
            int? suitID = null;
            EnumOptionSuitConfig suitConfig;
            if (!Enum.IsDefined(typeof(EnumOptionSuitConfig), configIdentity.suitConfigOption))
            {
                PluginLoggerHook.LogWarning?.Invoke($"Could not get option for intern suit config in config file, value {configIdentity.suitConfigOption} for {configIdentity.name}, now using random suit.");
                suitConfig = EnumOptionSuitConfig.Random;
            }
            else
            {
                suitConfig = (EnumOptionSuitConfig)configIdentity.suitConfigOption;
            }

            switch (suitConfig)
            {
                case EnumOptionSuitConfig.Fixed:
                    suitID = configIdentity.suitID;
                    break;

                case EnumOptionSuitConfig.Random:
                    suitID = null;
                    break;
            }

            // Voice
            InternVoice voice = new InternVoice(configIdentity.voiceFolder,
                                                configIdentity.volume,
                                                configIdentity.voicePitch);

            // InternIdentity
            return new InternIdentity(idIdentity,
                                      name,
                                      suitID,
                                      configIdentity.autoDefenseMode,
                                      voice);
        }

        public string[] GetIdentitiesNamesLowerCaseWithoutSpace()
        {
            if (InternIdentities == null)
            {
                return new string[0];
            }

            return InternIdentities
                        .Select(x => string.Join(' ', x.Name).ToLowerInvariant())
                        .ToArray();
        }

        public int GetNewIdentityToSpawn()
        {
            // Get identity
            int idNewIdentity;
            if (PluginRuntimeProvider.Context.Config.SpawnIdentitiesRandomly)
            {
                idNewIdentity = GetRandomAvailableAliveIdentityIndex();
            }
            else
            {
                idNewIdentity = GetNextAvailableAliveIdentityIndex();
            }

            // No more identities
            // Create new ones
            if (idNewIdentity == -1)
            {
                ExpandWithNewDefaultIdentities(numberToAdd: 1);
                return InternIdentities.Length - 1;
            }

            return idNewIdentity;
        }

        public int GetRandomAvailableAliveIdentityIndex()
        {
            IInternIdentity[] availableIdentities = InternIdentities.FilterAvailableAlive().ToArray();
            if (availableIdentities.Length == 0)
            {
                return -1;
            }

            Random randomInstance = new Random();
            int randomIndex = randomInstance.Next(0, availableIdentities.Length);
            return availableIdentities[randomIndex].IdIdentity;
        }

        public int GetNextAvailableAliveIdentityIndex()
        {
            IInternIdentity[] availableIdentities = InternIdentities.FilterAvailableAlive().ToArray();
            if (availableIdentities.Length == 0)
            {
                return -1;
            }

            return availableIdentities[0].IdIdentity;
        }

        public void ExpandWithNewDefaultIdentities(int numberToAdd)
        {
            Array.Resize(ref InternIdentities, InternIdentities.Length + numberToAdd);
            for (int i = InternIdentities.Length - numberToAdd; i < InternIdentities.Length; i++)
            {
                InternIdentities[i] = InitNewIdentity(i);
            }
        }

        public IInternIdentity? FindIdentityFromBodyName(string bodyName)
        {
            string name = bodyName.Replace("Body of ", "");
            return InternIdentities.FirstOrDefault(x => x.Name == name);
        }

        public int GetNbIdentitiesAvailable()
        {
            return PluginRuntimeProvider.Context.Config.MaxInternsAvailable - InternIdentities.FilterToDropOrSpawnedAlive().Count();
        }

        public int GetNbIdentitiesToDrop()
        {
            return InternIdentities.FilterToDropAlive().Count();
        }

        public int GetNbIddentitiesToDropOrSpawned()
        {
            return InternIdentities.FilterToDropOrSpawnedAlive().Count();
        }

        public int[] GetIdentitiesToDrop()
        {
            if (InternIdentities == null)
            {
                return new int[0];
            }

            return InternIdentities
                        .FilterToDropAlive()
                        .Select(x => x.IdIdentity)
                        .ToArray();
        }

        public int[] GetIdentitiesIDsSpawned()
        {
            if (InternIdentities == null)
            {
                return new int[0];
            }

            return InternIdentities
                        .FilterSpawned()
                        .Select(x => x.IdIdentity)
                        .ToArray();
        }

        public List<IInternIdentity> GetIdentitiesSpawned()
        {
            _queryBuffer.Clear();

            if (InternIdentities == null)
                return _queryBuffer;

            foreach (var identity in InternIdentities)
            {
                if (identity != null
                    && identity.Status == EnumStatusIdentity.Spawned)
                    _queryBuffer.Add(identity);
            }

            return _queryBuffer;
        }

        public bool IsAnIdentityToDrop()
        {
            foreach (var identity in InternIdentities)
            {
                if (identity != null
                    && identity.Status == EnumStatusIdentity.ToDrop
                    && identity.Alive)
                    return true;
            }
            return false;
        }

        public int GetNbIdentitiesSpawned()
        {
            return InternIdentities.FilterSpawnedAlive().Count();
        }

        public bool IsIdentityValidToCommand(IInternIdentity identity)
        {
            if (identity == null || !identity.Alive)
                return false;

            var ai = identity.InternAI;
            if (ai == null || ai.Npc == null)
                return false;

            var localPlayer = StartOfRound.Instance?.localPlayerController;
            if (localPlayer == null)
                return false;

            if (ai.OwnerClientId != localPlayer.actualClientId)
                return false;

            return !ai.IsSpawningAnimationRunning();
        }

        public bool IsIdentityCloseEnoughToCommand(IInternIdentity identity)
        {
            if (identity == null || !identity.Alive)
                return false;

            var ai = identity.InternAI;
            if (ai?.Npc == null)
                return false;

            return ai.NpcController.GetSqrDistanceWithLocalPlayer() <= InternManager.Instance.GetMaxDistanceCommand();
        }
    }

    internal static class IdentityEnumerableExtension
    {
        public static IEnumerable<IInternIdentity> FilterAvailableAlive(this IEnumerable<IInternIdentity> enumerable)
        {
            return enumerable.Where(x => x.Status == EnumStatusIdentity.Available && x.Alive);
        }

        public static IEnumerable<IInternIdentity> FilterToDropAlive(this IEnumerable<IInternIdentity> enumerable)
        {
            return enumerable.Where(x => x.Status == EnumStatusIdentity.ToDrop && x.Alive);
        }

        public static IEnumerable<IInternIdentity> FilterToDropOrSpawnedAlive(this IEnumerable<IInternIdentity> enumerable)
        {
            return enumerable.Where(x => (x.Status == EnumStatusIdentity.ToDrop || x.Status == EnumStatusIdentity.Spawned)
                                         && x.Alive);
        }

        public static IEnumerable<IInternIdentity> FilterSpawnedAlive(this IEnumerable<IInternIdentity> enumerable)
        {
            return enumerable.Where(x => x.Status == EnumStatusIdentity.Spawned && x.Alive);
        }

        public static IEnumerable<IInternIdentity> FilterSpawned(this IEnumerable<IInternIdentity> enumerable)
        {
            return enumerable.Where(x => x.Status == EnumStatusIdentity.Spawned);
        }
    }
}
