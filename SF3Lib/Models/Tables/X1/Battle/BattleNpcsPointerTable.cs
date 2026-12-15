using System.Collections.Generic;
using SF3.ByteData;
using SF3.Models.Structs.Shared;
using SF3.Models.Structs.X1.Battle;
using SF3.Types;

namespace SF3.Models.Tables.X1.Battle {
    public class BattleNpcsPointerTable : FixedSizeTable<BattleNpcsPointer> {
        protected BattleNpcsPointerTable(IByteData data, string name, int address, BattleHeader battleHeader, Dictionary<uint, ActorScript> actorScripts)
        : base(data, name, address, 4) {
            BattleHeader = battleHeader;
            ActorScripts = actorScripts;
        }

        public static BattleNpcsPointerTable Create(IByteData data, string name, int address, BattleHeader battleHeader, Dictionary<uint, ActorScript> actorScripts)
            => Create(() => new BattleNpcsPointerTable(data, name, address, battleHeader, actorScripts));

        public override bool Load()
            => Load((id, address) => new BattleNpcsPointer(Data, id, $"{(MapLeaderType) id} NPCs", address, BattleHeader, (MapLeaderType) id, ActorScripts));

        public BattleHeader BattleHeader { get; }
        public Dictionary<uint, ActorScript> ActorScripts { get; }
    }
}
