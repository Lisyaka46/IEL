namespace LibraryIEL.CORE.Delegates
{
    /// <summary>
    /// Делегат синхронной операции события
    /// </summary>
    public delegate void IELEventHandler<TEventArgs>(object? sender, TEventArgs e)
        where TEventArgs : EventArgs;

    /// <summary>
    /// Делегат асинхронной операции события
    /// </summary>
    public delegate Task IELAsyncEventHandler<TEventArgs>(object? sender, TEventArgs e)
        where TEventArgs : EventArgs;
}
