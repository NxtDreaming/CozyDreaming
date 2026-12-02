using CozyCanvas.Utilities;
using Networking;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CozyComforts
{
    internal static class GameExtension
    {
        public static NetworkingManager Net => Extension.Found<NetworkingManager>();

        public static PlayerCharacter LocalCharacter => PlayerTracker.MyPlayer != null ? PlayerTracker.MyPlayer.SpawnedCharacter : null;
        public static PlayerCharacterMovement LocalMovement => LocalCharacter != null ? LocalCharacter.Movement : null;
        public static PlayerCharacterStatusEffects LocalEffects => LocalCharacter != null ? LocalCharacter.StatusEffects : null;

        public static bool IsLocal(this PlayerCharacterAnimation animation) => LocalCharacter != null && LocalCharacter.Animation == animation;
    }
}
