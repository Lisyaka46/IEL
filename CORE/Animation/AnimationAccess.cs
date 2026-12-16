namespace LibraryIEL.CORE.Animation
{
    internal class AnimationAccess : IDisposable
    {
        /// <summary>
        /// Токен управляющий асинхронной операцией анимирования
        /// </summary>
        internal readonly CancellationTokenSource TokenSource;

        /// <summary>
        /// Асинхронная операция анимирования
        /// </summary>
        internal Task TaskAnimation;

        /// <summary>
        /// Инициализировать управляемый процесс анимирования
        /// </summary>
        /// <param name="SourceAnimation">Асинхронная операция анимирования</param>
        /// <param name="SourceToken">Токен, управляющий операцией анимирования</param>
        internal AnimationAccess(in Task SourceAnimation, in CancellationTokenSource SourceToken)
        {
            TaskAnimation = SourceAnimation;
            TokenSource = SourceToken;
        }

        /// <summary>
        /// Принудительно остановить анимирование
        /// </summary>
        internal async Task Stop()
        {
            if (TaskAnimation.IsCompleted || TaskAnimation.IsCanceled) return;
            TokenSource.Cancel();
            try
            {
                await TaskAnimation;
            } catch { }
        }

        /// <summary>
        /// Выгрузить и освободить все ресурсы объекта
        /// </summary>
        public void Dispose()
        {
            TokenSource.Dispose();
            TaskAnimation.Dispose();
            GC.SuppressFinalize(this);
        }
    }
}
