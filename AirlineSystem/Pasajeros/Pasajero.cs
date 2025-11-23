public class Pasajero
{
    public int Id { get; }
    public string NombreCompleto { get; }
    public string TipoDocumento { get; }
    public string NumeroDocumento { get; }
    public string Email { get; }
    public string Celular { get; set; }

    public Pasajero(int id, string nombreCompleto, string tipoDocumento, string numeroDocumento, string email)
    {
        Id = id;
        NombreCompleto = nombreCompleto;
        TipoDocumento = tipoDocumento;
        NumeroDocumento = numeroDocumento;
        Email = email;
    }

    public override string ToString()
        => $"{Id}: {NombreCompleto} | {TipoDocumento} {NumeroDocumento} | {Email} | Cel: {Celular}";
}
