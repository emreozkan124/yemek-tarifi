namespace Cekirdek;


public abstract record Sonuc<T>;

public sealed record Basarili<T>(T Deger) : Sonuc<T>;

public sealed record Hatali<T>(string Neden) : Sonuc<T>;
