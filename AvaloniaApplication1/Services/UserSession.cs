using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AvaloniaApplication1.Services;

[JsonConverter(typeof(JsonStringEnumConverter<UserRole>))]
public enum UserRole { Operator, Engineer, Administrator }
public sealed record UserRights(UserRole Role, bool Mimic=true, bool ChildScreens=true, bool Write=false);
public sealed class UserSession
{
    private readonly string _log;
    private readonly object _gate=new();
    public string User { get; }
    public UserRights Rights { get; }
    public bool Managed { get; }
    public bool LogFailed { get; private set; }

    public UserSession(string user,string policy,string log)
    {
        User=user;
        _log=log;
        try
        {
            var entries=JsonSerializer.Deserialize<Dictionary<string,UserRights>>(File.ReadAllText(policy));
            Managed=true;
            Rights=entries?.GetValueOrDefault(user) ?? new(UserRole.Operator,false,false);
            if (!Enum.IsDefined(Rights.Role)) Rights=new(UserRole.Operator,false,false);
        }
        catch (FileNotFoundException) { Rights=new(UserRole.Administrator,true,true,true); }
        catch (Exception) { Managed=true; Rights=new(UserRole.Operator,false,false); }
        Record("Вход",Rights.Role.ToString());
    }

    public bool Allows(UserRole required) => Rights.Role>=required;
    public void Record(string action,string result)
    {
        lock (_gate)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_log)!);
                File.AppendAllText(_log,JsonSerializer.Serialize(new { time=DateTimeOffset.Now, user=User, action, result },
                    new JsonSerializerOptions { Encoder=System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping })+Environment.NewLine);
            }
            catch (Exception) { LogFailed=true; }
        }
    }
    public string[] Recent()
    {
        lock (_gate)
        {
            try { return File.ReadLines(_log).TakeLast(100).Reverse().ToArray(); }
            catch (Exception) { return ["Журнал недоступен"]; }
        }
    }
}
