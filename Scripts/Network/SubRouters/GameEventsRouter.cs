namespace Network.Routing
{
    using Core;
    using Network.Models;
    using Newtonsoft.Json;
    using System;

    public class GameEventsRouter
    {
        public Action<GameStartedPacket> OnGameStarted { get; set; }
        public Action<GameEndedPacket> OnGameEnded { get; set; }
        public Action<MoveResultPacket> OnMoveMade { get; set; }
        public Action<DragUpdatePacket> OnDragUpdate { get; set; }
        public Action<DragEndPacket> OnDragEnd { get; set; }
        public Action<SuggestDrawRequest> OnDrawRequest { get; set; }
        public Action<SuggestDrawResponse> OnDrawResponse { get; set; }
                

        public void Route(string json)
        {
            GameEventPacket gamePacket = JsonConvert.DeserializeObject<GameEventPacket>(json);

            switch (gamePacket.Event)
            {
                case GameEvent.GameStarted:
                    OnGameStarted?.Invoke(JsonConvert.DeserializeObject<GameStartedPacket>(json));
                    break;

                case GameEvent.GameEnded:
                    OnGameEnded?.Invoke(JsonConvert.DeserializeObject<GameEndedPacket>(json));
                    break;

                case GameEvent.MoveMade:
                    OnMoveMade?.Invoke(JsonConvert.DeserializeObject<MoveResultPacket>(json));
                    break;

                case GameEvent.DragUpdate:
                    OnDragUpdate?.Invoke(JsonConvert.DeserializeObject<DragUpdatePacket>(json));
                    break;

                case GameEvent.DragEnd:
                    OnDragEnd?.Invoke(JsonConvert.DeserializeObject<DragEndPacket>(json));
                    break;

                case GameEvent.DrawRequest:
                    OnDrawRequest?.Invoke(JsonConvert.DeserializeObject<SuggestDrawRequest>(json));
                    break;

                case GameEvent.DrawResponse:
                    OnDrawResponse?.Invoke(JsonConvert.DeserializeObject<SuggestDrawResponse>(json));
                    break;
            }
        }
    }
}