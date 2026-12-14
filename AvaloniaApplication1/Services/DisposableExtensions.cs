using System;
using System.Reactive.Disposables;

namespace AvaloniaApplication1.Services
{
    /// <summary>
    /// Регистрирует подписку в составном владельце времени жизни без зависимости от ReactiveUI.
    /// </summary>
    internal static class DisposableExtensions
    {
        public static T DisposeWith<T>(this T disposable, CompositeDisposable disposables)
            where T : IDisposable
        {
            if (disposable is null) throw new ArgumentNullException(nameof(disposable));
            if (disposables is null) throw new ArgumentNullException(nameof(disposables));

            disposables.Add(disposable);
            return disposable;
        }
    }
}
