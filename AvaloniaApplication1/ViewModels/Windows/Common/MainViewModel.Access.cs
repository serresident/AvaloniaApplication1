using AvaloniaApplication1.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace AvaloniaApplication1.ViewModels.Windows.Common;

public partial class MainViewModel
{
    private readonly UserSession? _user;
    [ObservableProperty] private bool _accessVisible;
    [ObservableProperty] private string[] _auditRows=[];
    public string SessionDetails => _user==null ? "Тестовая сессия" :
        $"{_user.User} • {_user.Rights.Role} • "+(_user.Managed ? "users.json" : "Без политики доступа")+
        (_user.LogFailed ? " • ошибка журнала" : "");

    private bool Permit(string action,UserRole role=UserRole.Engineer,bool screen=true)
    {
        var allowed=screen && (_user?.Allows(role) ?? true);
        _user?.Record(action,allowed ? "Разрешено" : "Отказ");
        if (!allowed) ShowToast("Недостаточно прав");
        return allowed;
    }

    [RelayCommand]
    private void Access()
    {
        AuditRows=_user?.Allows(UserRole.Administrator)==true ? _user.Recent() : ["Журнал доступен администратору"];
        AccessVisible=true;
    }
    [RelayCommand] private void HideAccess() => AccessVisible=false;
}
