using System.Data.Common;

namespace DatabaseObjects;

public sealed class ExportSource : IDisposable
{
    private bool _disposedValue;
    public required DbConnection Connection { get; init; } // must be a connected, open connection
    public required DbDataReader Reader { get; init; } // must be a connected, open, ready-to-read reader

    private void Dispose(bool disposing)
    {
        if (_disposedValue) return;
        if (disposing)
        {
            if (!Reader.IsClosed)
            {
                Reader.Close();
            }
                
            if (Connection.State == System.Data.ConnectionState.Open)
            {
                Connection.Close();
            }
        }
            
        // TODO: free unmanaged resources (unmanaged objects) and override finalizer
        _disposedValue = true;
    }
    
    // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
    // ~ExportSource()
    // {
    //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
    //     Dispose(disposing: false);
    // }
    // A Finalizer (the ~ClassName() method) is a mechanism for non-deterministic cleanup of unmanaged resources.
    // A safety net to clean up unmanaged resources if a developer forgets to call Dispose().
    // It runs some time later when the Garbage Collector determines the object is no longer reachable and is
    // ready to be collected.
    // Having a finalizer makes object creation and garbage collection slower because objects with finalizers
    // must be placed on a special queue for later processing.
    
    public void Dispose()
    {
        // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        Dispose(disposing: true);
        // ReSharper disable once GCSuppressFinalizeForTypeWithoutDestructor
        GC.SuppressFinalize(this);
    }
}