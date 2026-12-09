namespace Cekirdek;


public interface IDepo<T>
{
    Task<IReadOnlyList<T>> OkuAsync(CancellationToken iptal = default);

    Task YazAsync(IReadOnlyList<T> ogeler, CancellationToken iptal = default);
}
