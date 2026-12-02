using BepInEx.Configuration;

namespace CozyComforts.Modules.Interface
{
    public interface IModule
    {
        void Register(ConfigFile config);
    }
    public interface IGui
    {
        void OnGui();
    }
    public interface IUpdate
    {
        void OnUpdate();
    }
    public interface ILateUpdate
    {
        void OnLateUpdate();
    }
}
