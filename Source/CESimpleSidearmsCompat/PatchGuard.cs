using System;
using HarmonyLib;
using Verse;

namespace CESimpleSidearmsCompat
{
    /// <summary>
    /// Failure doctrine for every patch class here - so a broken assumption turns a feature off,
    /// never crashes:
    ///
    /// 1. Attribute pins - an exact target signature; a moved/renamed target won't bind.
    /// 2. Prepare guards (Require/RequireType) - confirm the target + depended-on types exist,
    ///    else log the gameplay consequence and skip the class.
    /// 3. Thin-outer/NoInlining-inner split - the outer try/catch keeps a throw out of the game
    ///    (Log.ErrorOnce) and falls back to upstream behavior.
    /// </summary>
    internal static class PatchGuard
    {
        internal const string LogPrefix = "[CE+SimpleSidearms] ";

        /// <summary>
        /// Shared by every Prepare: check if target method exists.
        /// </summary>
        internal static bool Require(Type type, string method, Type[] args, string consequence)
        {
            if (AccessTools.Method(type, method, args) != null)
            {
                return true;
            }
            Log.Error($"{LogPrefix}{type.Name}.{method} not found - {consequence} "
                      + "The mod that declares it probably moved it.");
            return false;
        }

        /// <summary>Prepare guard for a TYPE a patch body depends on beyond its target.</summary>
        internal static bool RequireType(string fullName, string consequence)
        {
            if (AccessTools.TypeByName(fullName) != null)
            {
                return true;
            }
            Log.Error($"{LogPrefix}{fullName} not found - {consequence} "
                      + "The mod that declares it probably moved it.");
            return false;
        }
    }

    /// <summary>
    /// SS enum values.
    /// </summary>
    internal static class SSEnums
    {
        internal static readonly bool Resolved;
        internal static readonly PeteTimesSix.SimpleSidearms.Utilities.Enums.DroppingModeEnum Combat;
        internal static readonly PeteTimesSix.SimpleSidearms.Utilities.Enums.DroppingModeEnum UsedUp;
        internal static readonly PeteTimesSix.SimpleSidearms.Utilities.Enums.PrimaryWeaponMode Melee;

        static SSEnums()
        {
            Resolved = TryResolve("Combat", out Combat)
                       & TryResolve("UsedUp", out UsedUp)
                       & TryResolve("Melee", out Melee);
        }

        internal static bool Require(string consequence)
        {
            if (Resolved)
            {
                return true;
            }
            Log.Error(PatchGuard.LogPrefix + "A Simple Sidearms enum member could not be resolved "
                      + $"by name - {consequence}");
            return false;
        }

        private static bool TryResolve<T>(string name, out T value) where T : struct
        {
            if (Enum.TryParse(name, out value))
            {
                return true;
            }
            Log.Error($"{PatchGuard.LogPrefix}Simple Sidearms enum {typeof(T).Name}.{name} no longer exists.");
            return false;
        }
    }
}
