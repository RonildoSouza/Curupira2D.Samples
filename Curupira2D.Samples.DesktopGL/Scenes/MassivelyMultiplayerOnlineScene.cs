using Curupira2D.Samples.DesktopGL.Common.Scenes;
using Curupira2D.Samples.DesktopGL.Systems.MassivelyMultiplayerOnline;
using System.Threading.Tasks;
using WebSocketClient;

namespace Curupira2D.Samples.DesktopGL.Scenes
{
    class MassivelyMultiplayerOnlineScene : SceneBase
    {
        internal const string WS_CHANNEL = $"ROOM_{nameof(MassivelyMultiplayerOnlineScene)}_001";
        internal WSClient WSClient { get; private set; }

        public MassivelyMultiplayerOnlineScene()
        {
            WSClient = new WSClient(WS_CHANNEL);
        }

        public override void LoadContent()
        {
            SetTitle(nameof(MassivelyMultiplayerOnlineScene));

            AddSystem<PlayerControllerSystem>();
            AddSystem<EnemiesControllerSystem>();

            ShowControlTips("MOVIMENT: Keyboard Arrows OR WASD");

            base.LoadContent();
        }

        public override void UnloadContent()
        {
            base.UnloadContent();
            Task.Factory.StartNew(async () => await WSClient.DisposeAsync().ConfigureAwait(true));
        }

        internal void WSSendMessage(string message) => WSClient?.Send(new Message(WS_CHANNEL, message));
    }
}
