using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;

namespace AcEvoBridge.Telemetry;

/// <summary>Un bloc de la mémoire partagée d'ACE, en lecture seule : jamais créé, jamais écrit.</summary>
internal sealed class SharedBlock<T> : IDisposable where T : unmanaged
{
    private readonly MemoryMappedFile _file;
    private readonly MemoryMappedViewAccessor _view;
    private readonly byte[] _buffer = new byte[Marshal.SizeOf<T>()];

    private SharedBlock(MemoryMappedFile file)
    {
        _file = file;
        _view = file.CreateViewAccessor(0, 0, MemoryMappedFileAccess.Read);
    }

    public bool IsLargeEnough => _view.Capacity >= _buffer.Length;

    /// <summary>Octets de la dernière lecture.</summary>
    public ReadOnlySpan<byte> Bytes => _buffer;

    /// <summary>Ouvre le bloc, ou renvoie null si le jeu ne l'a pas créé.</summary>
    public static SharedBlock<T>? TryOpen(string name)
    {
        try
        {
            return new SharedBlock<T>(MemoryMappedFile.OpenExisting(@"Local\" + name, MemoryMappedFileRights.Read));
        }
        catch (FileNotFoundException)
        {
            return null;
        }
    }

    /// <summary>Copie la structure ; recommence si packetId (premier champ) a changé pendant la copie.</summary>
    public T Read(bool hasPacketId = true)
    {
        for (var attempt = 0; attempt < 20; attempt++)
        {
            _view.ReadArray(0, _buffer, 0, _buffer.Length);
            if (!hasPacketId || _view.ReadInt32(0) == BitConverter.ToInt32(_buffer, 0))
            {
                break;
            }
        }

        return MemoryMarshal.Read<T>(_buffer);
    }

    public void Dispose()
    {
        _view.Dispose();
        _file.Dispose();
    }
}
