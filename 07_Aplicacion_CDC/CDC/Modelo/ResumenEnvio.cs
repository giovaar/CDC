namespace CDC.Modelo;

/// <summary>Resumen de solo lectura de un aviso enviado, para su emisor (CU-02).</summary>
public sealed record ResumenEnvio(int IdNotificacion, string Titulo, TipoAviso Tipo, DateTime Fecha,
                                  int Destinatarios, int Leidas);
