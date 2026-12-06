using UnityEngine;

namespace OperationZero
{
    public class MapSelection : MonoBehaviour
    {
        public enum MapId { Island, Desert, Jungle, Snow }
        [SerializeField] private MapId selectedMap = MapId.Island;
        public MapId SelectedMap => selectedMap;

        public void SelectIsland() => selectedMap = MapId.Island;
        public void SelectDesert() => selectedMap = MapId.Desert;
        public void SelectJungle() => selectedMap = MapId.Jungle;
        public void SelectSnow() => selectedMap = MapId.Snow;
    }
}
