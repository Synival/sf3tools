using System.Collections.Generic;
using CommonLib.Attributes;
using SF3.ByteData;
using SF3.Models.Structs.Shared;
using SF3.Models.Tables.X1.Town;
using SF3.Types;

namespace SF3.Models.Structs.X1.Battle {
    public class BattleNpcsPointer : Struct {
        private readonly int _pointerAddr;

        public BattleNpcsPointer(IByteData data, int id, string name, int address, BattleHeader battleHeader, MapLeaderType mapLeader, Dictionary<uint, ActorScript> actorScripts)
        : base(data, id, name, address, 0x04) {
            BattleHeader = battleHeader;
            MapLeader    = mapLeader;
            ActorScripts = actorScripts;

            _pointerAddr = Address; // 4 bytes
            UpdateNpcsTable();
        }

        [TableViewModelColumn(addressField: nameof(_pointerAddr), displayOrder: 0, isPointer: true, minWidth: 80)]
        [BulkCopy]
        public int Pointer {
            get => Data.GetInt32(_pointerAddr);
            set => Data.SetInt32(_pointerAddr, value);
        }

        private void UpdateNpcsTable() {
            if (Pointer == 0) {
                _npcTable = null;
                return;
            }

            if (_npcTable != null && Pointer == NpcTable.Address)
                return;

            try {
                _npcTable = NpcTable.Create(Data, $"BattleNpcs_{MapLeader}", Pointer - BattleHeader.RamAddress, ActorScripts);
            }
            catch {
                _npcTable = null;
            }
        }

        public BattleHeader BattleHeader { get; }
        public MapLeaderType MapLeader { get; }
        public Dictionary<uint, ActorScript> ActorScripts { get; }

        private NpcTable _npcTable = null;
        public NpcTable NpcTable => _npcTable;
    }
}
