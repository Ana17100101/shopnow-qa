namespace ShopNow.Api;

public sealed record KeyRecord(string Customer, string Operation, string Key, string Fingerprint, Guid? OrderId, DateTimeOffset CreatedAt);

/// <summary>Datos que se guardan o se leen juntos. En <see cref="IStorage.Save"/> solo lleva lo que cambió.</summary>
public sealed record Batch(
    List<Customer> Customers,
    List<Product> Products,
    Dictionary<string, Dictionary<string, int>> Carts,
    List<Order> Orders,
    List<KeyRecord> Keys)
{
    /// <summary>Borra todo lo anterior antes de guardar.</summary>
    public bool ReplaceAll { get; init; }
}

/// <summary>Almacenamiento permanente opcional. Sin él, los datos solo están en memoria.</summary>
public interface IStorage
{
    /// <summary>Devuelve null si todavía no hay datos.</summary>
    Batch? Load();

    /// <summary>Guarda el lote completo en una sola transacción, o nada.</summary>
    void Save(Batch batch);
}
